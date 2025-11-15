# 🖥️ Transpes Inventory System

This repository contains a console-based inventory system developed for the *Fundamentals of Information Systems* course at **PUC Minas**.  
The project simulates how a logistics company (Transpes) manages its Hardware and Software inventory using file manipulation in **C#**.

The system reads a `.dat` file, identifies the correct section, and displays the information directly in the console through an interactive menu.

---

## 📂 Project Overview

The objective of this project is to demonstrate:
- Reading external files in C#
- Parsing and filtering file content
- Displaying data dynamically based on user input
- Building a clean and structured console application

This project reflects a real-world scenario where companies keep inventories in text-based or exported formats and need tools to interpret and present this data.

---

## 🚀 Features

### ✅ **Interactive Console Menu**
The user can select:
- Hardware Inventory  
- Software Inventory  
- Full Inventory  
- Exit Program  

### ✅ **Reads and Parses `.dat` File**
- Identifies sections marked as `[HARDWARE]` and `[SOFTWARE]`
- Displays only the chosen section
- Avoids printing blank or unnecessary lines

### ✅ **File Manipulation**
Uses:
- `File.ReadLines()` → to read line-by-line
- `File.ReadAllText()` → to show the full inventory
- Logic to detect sections dynamically

### ✅ **Clean and Expandable Structure**
- Functions separated into `ShowInventory()` and `ShowFullInventory()`
- Easy to add features like “Add Item”, “Remove Item”, “Search”, etc.

---

## 📁 File Structure

```

Transpes-Inventory-System/
│
├── InventorySystem.cs // Main C# source code
├── inventory.dat // Hardware and software inventory file
└── README.md // Documentation

```

---

## 🧠 How it Works
1. The program loads the `inventory.dat` file.
2. The user chooses which section to display (hardware/software/full).
3. The system identifies the correct section by reading the file line by line.
4. Only the selected part is printed on the console.

This demonstrates proper **file handling**, not just writing a file, but **reading and interpreting** its content dynamically.

---

## 🛠️ Technologies Used
- **C# (.NET SDK)**
- **PowerShell / Terminal**
- **Visual Studio Code**

## ▶️ How to Run
Make sure you have the .NET SDK installed! 

Open the project folder and run the application using:

``` dotnet run ```

You will see an interactive menu. Select an option and the system will display only the relevant part of the inventory.