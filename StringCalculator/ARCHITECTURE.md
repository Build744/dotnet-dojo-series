# String Calculator - Final Architecture Documentation

## 📐 Architecture Overview

This String Calculator implementation follows **SOLID principles** and uses **Object-Oriented Programming** best practices. The solution is composed of multiple specialized classes, each with a single responsibility.

## 🏗️ Component Structure

```
StringCalculator (Orchestrator)
├── NumberParser (Parsing)
├── Tokenizer (Tokenization)
├── DelimiterExtractor (Custom Delimiter Handling)
├── IValidator (Validation Interface)
└── NegativeNumberValidator (Concrete Validator)
```

## 📦 Classes and Responsibilities

### 1. **StringCalculator** (Orchestrator)
- **Responsibility**: High-level coordination of the addition operation
- **Dependencies**: NumberParser, Tokenizer, DelimiterExtractor, IValidator
- **Key Methods**:
  - `Add(string numbers)`: Main public method
  - `ProcessWithCustomDelimiter()`: Handles custom delimiter format
  - `SumNumbers()`: Orchestrates parsing, validation, and summation
  - `FilterValidNumbers()`: Filters out numbers > 1000

### 2. **NumberParser** (Parsing)
- **Responsibility**: Convert strings to integers
- **Principle**: Single Responsibility Principle (SRP)
- **Key Methods**:
  - `Parse(string number)`: Parse single number
  - `ParseMultiple(string[] numbers)`: Parse array of numbers

### 3. **Tokenizer** (Tokenization)
- **Responsibility**: Split strings based on delimiters
- **Principle**: Single Responsibility Principle (SRP)
- **Key Methods**:
  - `ContainsDelimiter(string input)`: Check for delimiter presence
  - `Tokenize(string input)`: Split string into tokens

### 4. **DelimiterExtractor** (Custom Delimiter Handling)
- **Responsibility**: Extract custom delimiter configuration from input
- **Format**: `//[delimiter]\n[numbers]`
- **Key Methods**:
  - `HasCustomDelimiter(string input)`: Detect custom delimiter format
  - `Extract(string input)`: Extract delimiter and numbers

### 5. **IValidator** (Interface)
- **Responsibility**: Define validation contract
- **Principle**: Open/Closed Principle, Strategy Pattern
- **Key Method**:
  - `Validate(int[] numbers)`: Validate numbers

### 6. **NegativeNumberValidator** (Concrete Validator)
- **Responsibility**: Validate that no negative numbers are present
- **Principle**: Strategy Pattern implementation
- **Behavior**: Throws `ArgumentException` listing all negatives

## 🎯 SOLID Principles Applied

| Principle | Application |
|-----------|-------------|
| **Single Responsibility** | Each class has one reason to change (parsing, tokenizing, validating, extracting) |
| **Open/Closed** | New validators can be added without modifying existing code (via IValidator interface) |
| **Liskov Substitution** | Any IValidator implementation can be used interchangeably |
| **Interface Segregation** | Small, focused interfaces (IValidator has one method) |
| **Dependency Inversion** | StringCalculator depends on IValidator abstraction, not concrete implementation |

## 🔄 Processing Flow

### Standard Input: `"1,2,3"`
1. StringCalculator.Add() receives input
2. Tokenizer splits by default delimiters (`,` `\n`)
3. NumberParser converts strings to integers
4. NegativeNumberValidator validates (no negatives)
5. FilterValidNumbers removes numbers > 1000
6. CalculateSum returns the result

### Custom Delimiter: `"//;\n1;2;3"`
1. DelimiterExtractor detects custom format
2. Extracts delimiter (`;`) and numbers (`"1;2;3"`)
3. Creates Tokenizer with custom delimiter
4. Follows standard flow from step 3

## 📊 Supported Features

✅ Empty string returns 0  
✅ Single number  
✅ Multiple numbers with comma delimiter  
✅ Multiple numbers with newline delimiter  
✅ Mixed delimiters (comma and newline)  
✅ Custom single-character delimiters  
✅ Negative number validation (throws exception)  
✅ Numbers > 1000 are ignored  

## 🧪 Test Coverage

All features are covered by unit tests following the TDD approach:
- Empty string tests
- Single number tests
- Multiple numbers tests
- Mixed delimiter tests
- Negative number exception tests
- Large number filtering tests
- Custom delimiter tests

## 🚀 Future Extensions

The architecture is designed for easy extension:
- Add new validators implementing `IValidator`
- Support multi-character delimiters in `DelimiterExtractor`
- Add delimiter bracket notation: `//[***]\n1***2***3`
- Add multiple delimiter support: `//[*][%]\n1*2%3`

## 📝 Code Quality

- ✅ Full XML documentation on all public members
- ✅ Descriptive method and variable names
- ✅ Guard clauses for early returns
- ✅ LINQ for declarative operations
- ✅ Proper exception handling
- ✅ Immutable dependencies (readonly fields)

