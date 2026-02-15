# Screen to Text

**Screen to Text** is a utility for extracting text from screenshots and automatically copying it to the clipboard. The program uses the [Tesseract OCR](https://github.com/tesseract-ocr/tesseract) library and supports English and Russian languages.

---

## Features

The program runs in the system tray and provides easy access to key functions via the tray icon context menu:

- **Automatic text recognition from clipboard images**
  - Monitors the clipboard for new images.
  - When a new image is detected, the text on it is automatically recognized.
  - The recognized text is copied back to the clipboard.

- **Tray menu options**
  - **Open Folder** — opens the folder where the application is located.
  - **View Code** — opens the linked file (`ConsoleApp.lnk`) to view the source or related code.
  - **Enable/Disable Monitoring** — toggles automatic clipboard monitoring on or off.
  - **Language Selection (En/Ru/En+Ru)** — switches OCR language between English, Russian, or both.
  - **Exit** — closes the application.

---

## Usage

1. Run the application. It will minimize to the system tray.
2. Copy an image containing text to the clipboard.
3. If monitoring is enabled, the program will recognize the text and copy it to the clipboard automatically.
4. Use the tray icon to access other functions such as opening the folder, changing OCR language, or exiting the program.

---

## Installation

1. Download the executable and place it in a folder of your choice.
2. Make sure the `tessdata` folder with language data is in the same directory as the executable.
3. Run the application (`ScreenToText.exe`).

---

## Notes

- The program currently supports English (`eng`) and Russian (`rus`) languages.
- Clipboard monitoring can be turned on or off at any time via the tray menu.
- For best results, ensure the images are clear and high-resolution.

---

## License

Include your license here (e.g., MIT, GPL) if you plan to share this repository.