using System;
using System.Globalization;
using UnityEngine;

public static class SimpleFunctionParser
{
    // Public entry point
    public static float Evaluate(string function, float x)
    {
        if (function == null) throw new ArgumentNullException(nameof(function));
        var lexer = new Lexer(function);
        var tokens = lexer.Tokenize();
        var parser = new Parser(tokens, x);
        return parser.ParseExpression();
    }


    // ===== Lexer =====
    enum TokenType { Number, Identifier, X, Plus, Minus, Star, Slash, Caret, LParen, RParen, End }

    struct Token
    {
        public TokenType Type;
        public string Text;   // For Identifier / raw token
        public float Number;  // For Number
        public Token(TokenType type, string text, float number = 0f)
        {
            Type = type; Text = text; Number = number;
        }
        public override string ToString() => Type == TokenType.Number ? Number.ToString(CultureInfo.InvariantCulture) : $"{Type}({Text})";
    }

    sealed class Lexer
    {
        private readonly string _s;
        private int _i;

        public Lexer(string s)
        {
            _s = (s ?? "").ToLowerInvariant();
            _i = 0;
        }

        private char Peek() => _i < _s.Length ? _s[_i] : '\0';
        private char Next() => _i < _s.Length ? _s[_i++] : '\0';

        public System.Collections.Generic.List<Token> Tokenize()
        {
            var list = new System.Collections.Generic.List<Token>();
            while (true)
            {
                // Skip whitespace
                while (char.IsWhiteSpace(Peek())) Next();

                char c = Peek();
                if (c == '\0') { list.Add(new Token(TokenType.End, "")); break; }

                if (char.IsDigit(c) || c == '.')
                {
                    int start = _i;
                    bool dotSeen = c == '.';
                    Next();
                    while (char.IsDigit(Peek()) || (!dotSeen && Peek() == '.'))
                    {
                        if (Peek() == '.') dotSeen = true;
                        Next();
                    }
                    string numStr = _s.Substring(start, _i - start);
                    if (!float.TryParse(numStr, NumberStyles.Float, CultureInfo.InvariantCulture, out float value))
                        throw new FormatException($"Invalid number '{numStr}'");
                    list.Add(new Token(TokenType.Number, numStr, value));
                    continue;
                }

                if (char.IsLetter(c))
                {
                    int start = _i;
                    while (char.IsLetter(Peek())) Next();
                    string ident = _s.Substring(start, _i - start);
                    if (ident == "x") list.Add(new Token(TokenType.X, "x"));
                    else list.Add(new Token(TokenType.Identifier, ident));
                    continue;
                }

                switch (c)
                {
                    case '+': Next(); list.Add(new Token(TokenType.Plus, "+")); break;
                    case '-': Next(); list.Add(new Token(TokenType.Minus, "-")); break;
                    case '*': Next(); list.Add(new Token(TokenType.Star, "*")); break;
                    case '/': Next(); list.Add(new Token(TokenType.Slash, "/")); break;
                    case '^': Next(); list.Add(new Token(TokenType.Caret, "^")); break;
                    case '(': Next(); list.Add(new Token(TokenType.LParen, "(")); break;
                    case ')': Next(); list.Add(new Token(TokenType.RParen, ")")); break;
                    default:
                        throw new FormatException($"Unexpected character '{c}' at position {_i}");
                }
            }
            return list;
        }
    }

    // ===== Parser (recursive descent) =====
    sealed class Parser
    {
        private readonly System.Collections.Generic.List<Token> _toks;
        private int _pos;
        private readonly float _x;

        public Parser(System.Collections.Generic.List<Token> toks, float x)
        {
            _toks = toks;
            _pos = 0;
            _x = x;
        }

        private Token Peek(int offset = 0) => (_pos + offset) < _toks.Count ? _toks[_pos + offset] : new Token(TokenType.End, "");
        private Token Next() => _toks[_pos++];

        private bool Match(TokenType t)
        {
            if (Peek().Type == t) { _pos++; return true; }
            return false;
        }

        private void Expect(TokenType t, string msg)
        {
            if (!Match(t)) throw new FormatException(msg);
        }

        // Grammar:
        // Expr  := Term { ('+' | '-') Term }*
        // Term  := Power { ( ('*' | '/') | implicitMul ) Power }*
        // Power := Unary { '^' Power }?   // right-associative
        // Unary := { ('+' | '-') } Primary
        // Primary := NUMBER | 'x' | IDENT '(' Expr ')'  | '(' Expr ')' | CONST
        // implicitMul when next token starts a Primary (NUMBER | IDENT | 'x' | '(')
        public float ParseExpression()
        {
            float value = ParseTerm();
            while (true)
            {
                if (Match(TokenType.Plus)) value += ParseTerm();
                else if (Match(TokenType.Minus)) value -= ParseTerm();
                else break;
            }
            return value;
        }

        private float ParseTerm()
        {
            float value = ParsePower();
            while (true)
            {
                if (Match(TokenType.Star)) value *= ParsePower();
                else if (Match(TokenType.Slash)) value /= ParsePower();
                else if (StartsPrimary(Peek())) // implicit multiplication, e.g., 2x or 3(x+1) or (x+1)(x-1)
                    value *= ParsePower();
                else break;
            }
            return value;
        }

        private bool StartsPrimary(Token t)
        {
            return t.Type == TokenType.Number
                || t.Type == TokenType.Identifier
                || t.Type == TokenType.X
                || t.Type == TokenType.LParen;
        }

        private float ParsePower()
        {
            float baseVal = ParseUnary();
            if (Match(TokenType.Caret))
            {
                // right-assoc: a^b^c = a^(b^c)
                float exp = ParsePower();
                baseVal = Mathf.Pow(baseVal, exp);
            }
            return baseVal;
        }

        private float ParseUnary()
        {
            int sign = 1;
            while (true)
            {
                if (Match(TokenType.Plus)) { /* no-op */ }
                else if (Match(TokenType.Minus)) sign = -sign;
                else break;
            }
            float v = ParsePrimary();
            return sign * v;
        }

        private float ParsePrimary()
        {
            Token t = Peek();

            if (Match(TokenType.Number))
                return t.Number;

            if (Match(TokenType.X))
                return _x;

            if (Match(TokenType.LParen))
            {
                float inner = ParseExpression();
                Expect(TokenType.RParen, "Missing ')' after expression");
                return inner;
            }

            if (Match(TokenType.Identifier))
            {
                string name = t.Text;

                // Function call IDENT '(' expr ')'
                if (Match(TokenType.LParen))
                {
                    float arg = ParseExpression();
                    Expect(TokenType.RParen, $"Missing ')' after {name}(");
                    return EvalFunction(name, arg);
                }

                // Constants (no parentheses)
                if (name == "pi") return Mathf.PI;
                if (name == "e") return Mathf.Exp(1f);

                // Bare identifiers not recognized
                throw new FormatException($"Unknown identifier '{name}'. Did you mean a function like {name}(...) or a constant like 'pi'?");
            }

            throw new FormatException($"Unexpected token {t.Type} '{t.Text}'");
        }

        private float EvalFunction(string name, float arg)
        {
            switch (name)
            {
                case "sin": return Mathf.Sin(arg);
                case "cos": return Mathf.Cos(arg);
                case "tan": return Mathf.Tan(arg);
                case "exp": return Mathf.Exp(arg);
                case "log": return Mathf.Log(arg);     // natural log
                case "sqrt": return Mathf.Sqrt(arg);
                case "abs": return Mathf.Abs(arg);
                default:
                    throw new FormatException($"Unknown function '{name}'");
            }
        }
    }
}
