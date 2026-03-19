# 🖥️ Mini Programming Language Interpreter

**Mini Programming Language Interpreter** is a custom-built interpreter developed in **C#**.
It allows you to write and execute simple `.lang` scripts with commands for variables, arithmetic, conditionals, loops, and input/output.

This project demonstrates how interpreters work by parsing and executing text-based instructions line by line.

---

## ⚡ Overview

- Supports **basic data types**: `INT`, `FLOAT`, `DOUBLE`, `STRING`
- Provides **arithmetic operations**: `ADD`, `SUB`, `MUL`, `DIV`, `INCREASE`
- Includes **control flow**:
  - `IF ... ELSE ... ENDIF`
  - `WHILE ... ENDWHILE`
- Handles **input/output**:
  - `PRINT` for displaying text and variables
  - `INPUT` for user input
- Detects **syntax errors** and invalid commands

---

## 📜 Example Program (`program2.lang`)

```lang
PRINT - WELCOME TO CALCULATOR - NEWLINE

SET choice INT
SET a DOUBLE
SET b DOUBLE
SET res DOUBLE

INPUT choice Enter Your Choice (1. Add, 2. Sub, 3. Div, 4. Mul):

IF choice = 1
    INPUT a Enter Number-a:
    INPUT b Enter Number-b:
    ADD a b INTO res
ENDIF

IF choice = 2
    INPUT a Enter Number-a:
    INPUT b Enter Number-b:
    SUB a b INTO res
ENDIF

IF choice = 3
    INPUT a Enter Number-a:
    INPUT b Enter Number-b:
    DIV a b INTO res
ENDIF

IF choice = 4
    INPUT a Enter Number-a:
    INPUT b Enter Number-b:
    MUL a b INTO res
ENDIF

IF choice < 1 OR choice > 4
    PRINT - INVALID INPUT (Please Choose Between 1 to 4) - NEWLINE
ENDIF

PRINT res NEWLINE
```

---

## ⚔️ Features

- **Variable declaration & assignment** with type safety.
- **Arithmetic operations** across multiple variables.
- **Conditional branching** with logical operators ( `AND`, `OR`).
- **Looping constructs** (`WHILE`, `ENDWHILE`).
- **Interactive input/output** for user-driven programs.
- **Error handling** for undeclared variables and invalid syntax

---

## 💻 Tech Stack

- Language: **C#**
- IDE: **VSCode**
- Tools: Git + GitHub
- Concept: **Custom interpreter for a mini programming language**

---

## 🚀 How to Run

`1` **Go To The Directory Where You Want To Download The Mini Interpreter**

`2` **Open The Terminal / PowerShell There**

`3` **Clone the repository:**

```bash
git clone https://github.com/SRSunny023/Mini-Programming-Language.git
```

`4` **Now Go To The Mini Interpreter Directory By Writing This Command In Terminal / PowerShell**

```bash
cd Mini-Programming-Language
```

`5` **Now Build and Run With a `.lang` File**

```bash
dotnet run SimpleCalculator.lang
```

`6` **Now You Can Run The Mini-Interpreter Anytime Using The Step-5 Command Just Make Sure You Are Inside The Mini-Programming-Language Directory**

## 📂 Project Structure

```bash
MINI-PROGRAMMING-LANGUAGE/
├── Programs/
│   ├── program.lang          # Sample Code
│   ├── program2.lang         # Sample Code
│   └── SimpleCalculator.lang # Sample Calculator Program
│
├── Interpreter.cs
├── Program.cs
├── .gitignore
├── Mini-Programming-Language.csproj
├── Mini-Programming-Language.sln
└── README.md
```

## 🎯 Future Improvements

`1` Add support for nested IF/WHILE blocks

`2` Implement functions/procedures for reusable code

`3` Extend to arrays and collections

`4` Add file I/O commands

`5` Build a compiler version that translates `.lang` into C# or IL

## 📝 Author

Siamur Rahman Sunny

Daffodil International University

Bangladesh
