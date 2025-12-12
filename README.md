# Educational Math Game – Master Thesis 🎓

This Unity project is part of my master thesis and serves as an educational application designed to support university students in learning applied mathematics more effectively.

The app is built around the principles of playful learning, microlearning, and immediate feedback. Through a set of interactive mini-games, students are encouraged to engage actively with mathematical concepts rather than passively consuming information.

Each lesson targets a specific skill or topic, providing a focused and motivating environment where learners can practice, explore, and receive feedback in real-time. The goal is to make studying math more approachable, engaging, and motivating.

The current version represents a research prototype developed and refined as part of this thesis. It includes a demonstration content set aligned with the PV189 Mathematics for Computer Graphics course (see: https://is.muni.cz/predmet/fi/podzim2024/PV189). The prototype has undergone initial user testing with students, providing a basis for future refinement and extension beyond the scope of this thesis.

![Ficademy Mini Games](Assets/mini games.png "Ficademy Mini Games")

---

## 🚀 Running the Application

Prebuilt binaries are available for **Windows, Linux, and macOS** at https://drive.google.com/drive/folders/1lh7r3nqg-MISpyzahlBfSXvM256yFUa7?usp=drive_link.

Download the appropriate archive for your operating system, unzip it, and run the application executable.

### 💻 Windows

Unzip the downloaded archive and run:
`Ficademy.exe`

### 🍎 macOS

Due to macOS security restrictions (Gatekeeper), additional steps may be required after downloading and unzipping.

#### Common Issues and Solutions:

| Issue | Solution | Terminal Command (if required) |
| :--- | :--- | :--- |
| File ends with `.download` | Remove the `.download` suffix before unzipping. | (N/A) |
| "The application ‘Ficademy.app’ can’t be opened" (Permission issue) | Grant execution permission to the main binary inside the package. | `chmod +x "Ficademy.app/Contents/MacOS/ficademy"` |
| App reported as "damaged" or blocked (Quarantine flag) | Remove the quarantine flag from the application bundle. | `xattr -cr <path-to-the-app>` or `xattr -r -d com.apple.quarantine <path-to-the-app>` |

> **Tip:** To verify the executable exists, right-click `Ficademy.app` and select **Show Package Contents**, then navigate to `Contents/MacOS/`.

### 🐧 Linux

On Linux, the executable permission may not be preserved after unzipping the archive.

1.  Open a terminal in the extracted application folder.
2.  Grant execution permission to the main binary:
    ```bash
    chmod +x Ficademy.x86_64
    ```
3.  Launch the application:
    ```bash
    ./Ficademy.x86_64
    ```

---

## Contact

If you encounter technical issues or have questions regarding the application, you may contact:

**Veronika Borýsková**  
Email: verca.bory@gmail.com  
Email: 492817@mail.muni.cz
