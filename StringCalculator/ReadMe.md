## 📝 README: Code Dojo - The String Calculator

### 📖 Subject Description

The **String Calculator** Dojo is a classic programming exercise designed to practice **Test-Driven Development (TDD)** and **Clean Code** principles. Participants will progressively develop a single public method, `Add(string numbers)`, within a `StringCalculator` class.

Starting with the simplest case (an empty string returns zero), the requirements will incrementally increase in complexity. This forces participants to continuously refactor their code, transforming it from a simple utility method into a well-structured, maintainable, and object-oriented component.

### 🎯 Objectives and Methodology

| Category | Description |
| :--- | :--- |
| **Primary Goal** | To implement the `Add` method according to all cumulative rules. |
| **Methodology** | Strict adherence to the **TDD Cycle**: **Red** (Write a failing test) $\rightarrow$ **Green** (Write the minimum code to pass the test) $\rightarrow$ **Refactor** (Improve the design without changing behavior). |
| **OOP Focus** | The refactoring steps will specifically challenge participants to use **Object-Oriented Programming (OOP)** principles (e.g., Single Responsibility Principle, Encapsulation, Strategy Pattern) to manage complexity. |

### 💪 Targeted Skills and Competencies

This dojo aims to reinforce the following competencies:

* **C\#/.NET Fundamentals:** Practical application of C\# syntax, types, exception handling, and standard library methods.
* **Test-Driven Development (TDD):** Mastering the TDD workflow and writing focused, isolated unit tests.
* **Unit Testing:** Writing effective, clear, and descriptive tests using an appropriate framework (e.g., xUnit, NUnit).
* **Clean Code & Refactoring:** Identifying code smells and applying refactoring techniques to improve readability, maintainability, and design.
* **Object-Oriented Programming (OOP):** Applying key OOP principles, particularly **Encapsulation** and **Separation of Concerns**, by introducing new classes or interfaces during refactoring (e.g., for handling validation or different parsing strategies).

-----

### 🛠️ Initial Setup

1.  **Project Setup:** Create a new .NET Solution (`StringCalculatorDojo`).
2.  **Code Project:** Add a C\# Class Library project (`StringCalculator`).
3.  **Test Project:** Add a Unit Test project (`StringCalculator.Tests`) and reference the `StringCalculator` project.
4.  **Initial Class:** Define the target method in the `StringCalculator` class:
    ```csharp
    public class StringCalculator
    {
        public int Add(string numbers)
        {
            // Implementation goes here
        }
    }
    ```

-----

### 📝 Step-by-Step Exercises (TDD Cycle)

Follow the **Red $\rightarrow$ Green $\rightarrow$ Refactor** cycle for every step.

#### **Step 1: The Empty String**

1.  **Red:** Write a test that asserts `Add("")` returns **0**.
2.  **Green:** Implement the minimum code to make the test pass.
3.  **Refactor:** *N/A.*

#### **Step 2: A Single Number**

1.  **Red:** Write tests for single-digit inputs (e.g., `"1"`, `"5"`).
2.  **Green:** Modify the implementation to parse and return the single number.
3.  **Refactor:** *N/A.*

#### **Step 3: Two Numbers**

1.  **Red:** Write a test for two numbers separated by a comma (e.g., `"1,2"` returns **3**).
2.  **Green:** Implement the logic to split by comma and sum the two numbers.
3.  **Refactor (Initial Clean-up):** Ensure the parsing logic is clean and handles the previous steps.

#### **Step 4: Unknown Amount of Numbers**

1.  **Red:** Write a test for multiple numbers separated by commas (e.g., `"1,2,3,4,5"` returns **15**).
2.  **Green:** Update the implementation to handle an arbitrary amount of numbers.
3.  **Refactor (OOP Opportunity):** Review your current `Add` method. Does it do too much (splitting, parsing, summing, validation implicitly)? *Consider if a dedicated **Parser** class or method would improve the design.*

#### **Step 5: New Line Separator**

1.  **Red:** Write a test that supports both commas and new lines (`\n`) as separators (e.g., `"1\n2,3"` returns **6**).
2.  **Green:** Modify the splitting logic to accommodate both delimiters.
3.  **Refactor (Design Principle):** The splitting logic is growing. Apply the **Single Responsibility Principle**. *Extract the logic that determines the tokens from the string into its own, well-named method or dedicated **Tokenizer** class.*

#### **Step 6: Negative Numbers (Exception Handling)**

1.  **Red:** Write a test for input containing one or more negative numbers (e.g., `"-1,2,-3"`).
    * The test must assert that an **`ArgumentException`** is thrown, and the exception message must list all negative numbers found.
2.  **Green:** Implement the necessary validation check before summing.
3.  **Refactor (OOP Focus: Validation Strategy):** The validation rule is complex. *Introduce an **`IValidator`** interface and implement a **`NegativeNumberValidator`** class to handle this rule. Update the `Add` method to use this validator.*

#### **Step 7: Ignore Large Numbers**

1.  **Red:** Write a test where numbers greater than **1000** should be ignored (e.g., `"2,1001"` returns **2**).
2.  **Green:** Add filtering logic to the number processing pipeline.
3.  **Refactor (LINQ & Readability):** Use C\# features like **LINQ** to make the filtering operation clean and declarative.

#### **Step 8: Custom Delimiters (The Final Challenge)**

1.  **Red:** Write a test to support a custom single-character delimiter defined at the start of the string: `//[delimiter]\n[numbers]` (e.g., `"//;\n1;2"` returns **3**).
2.  **Green:** Implement the logic to parse the custom delimiter and apply it to the splitting process.
3.  **Refactor (Final OOP Review):** At this point, the `Add` method should be a clean orchestration of smaller, focused components: **Parsing/Tokenizing**, **Validation**, and **Summation**. *Ensure your code is highly decoupled and that the `StringCalculator` class is only responsible for the high-level coordination.*

-----