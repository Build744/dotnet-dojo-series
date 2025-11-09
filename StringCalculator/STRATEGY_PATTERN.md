# Strategy Pattern Implementation - IValidator

## 📚 **Qu'est-ce que le Strategy Pattern ?**

Le **Strategy Pattern** est un patron de conception comportemental qui :
- Définit une **famille d'algorithmes**
- **Encapsule** chacun d'eux
- Les rend **interchangeables**
- Permet à l'algorithme de varier indépendamment des clients qui l'utilisent

## 🏗️ **Structure dans notre code**

```
┌─────────────────────────┐
│     IValidator          │ ◄─── Interface Strategy
│  (Interface)            │
├─────────────────────────┤
│ + Validate(int[])       │
└─────────────────────────┘
           ▲
           │ implements
           │
    ┌──────┴──────────────────────────┬─────────────────────┐
    │                                  │                     │
┌───┴──────────────────────┐  ┌───────┴────────────┐  ┌─────┴─────────────┐
│ NegativeNumberValidator  │  │  RangeValidator    │  │ CompositeValidator│
│ (Concrete Strategy 1)    │  │ (Concrete Strategy │  │ (Strategy + Comp.)│
├──────────────────────────┤  │         2)         │  ├───────────────────┤
│ + Validate(int[])        │  ├────────────────────┤  │ + Validate(int[]) │
│   - Rejects negatives    │  │ + Validate(int[])  │  │   - Chains multiple│
└──────────────────────────┘  │   - Checks range   │  │     validators    │
                              └────────────────────┘  └───────────────────┘

                    ┌─────────────────────────┐
                    │   StringCalculator      │ ◄─── Context
                    │     (Context)           │
                    ├─────────────────────────┤
                    │ - _validator: IValidator│ ◄─── Dépend de l'interface
                    │ + Add(string)           │
                    └─────────────────────────┘
```

## 💡 **Exemple d'utilisation**

### Scénario 1 : Validation des nombres négatifs (actuel)
```csharp
public class StringCalculator
{
    private readonly IValidator _validator;

    public StringCalculator()
    {
        _validator = new NegativeNumberValidator();  // ◄─── Stratégie 1
    }

    // Utilise _validator.Validate(numbers) sans connaître l'implémentation
}
```

### Scénario 2 : Validation de plage
```csharp
public class StringCalculator
{
    private readonly IValidator _validator;

    public StringCalculator()
    {
        _validator = new RangeValidator(0, 1000);  // ◄─── Stratégie 2
    }

    // Le code reste identique !
}
```

### Scénario 3 : Validation composite (plusieurs règles)
```csharp
public class StringCalculator
{
    private readonly IValidator _validator;

    public StringCalculator()
    {
        _validator = new CompositeValidator(
            new NegativeNumberValidator(),
            new RangeValidator(0, 10000)
        );  // ◄─── Combine plusieurs stratégies !
    }

    // Toujours le même code !
}
```

## ✅ **Avantages du Strategy Pattern**

| Avantage | Description | Dans notre code |
|----------|-------------|-----------------|
| **Open/Closed Principle** | Ouvert à l'extension, fermé à la modification | On peut ajouter `RangeValidator`, `EvenNumberValidator`, etc. sans modifier `StringCalculator` |
| **Encapsulation** | Chaque algorithme est isolé | La logique de validation des négatifs est dans `NegativeNumberValidator` |
| **Testabilité** | Facile à tester chaque stratégie isolément | On peut tester `NegativeNumberValidator` sans instancier `StringCalculator` |
| **Flexibilité** | Changement de comportement à runtime possible | On peut injecter différents validateurs via un constructeur paramétré |
| **Réutilisabilité** | Les stratégies peuvent être réutilisées | `NegativeNumberValidator` peut être utilisé dans d'autres contextes |

## 🔄 **Comment ça fonctionne ?**

### 1. **Définir l'interface** (IValidator)
```csharp
public interface IValidator
{
    void Validate(int[] numbers);  // ◄─── Contrat commun
}
```

### 2. **Implémenter des stratégies concrètes**
```csharp
public class NegativeNumberValidator : IValidator
{
    public void Validate(int[] numbers)
    {
        // Algorithme spécifique pour rejeter les négatifs
    }
}

public class RangeValidator : IValidator
{
    public void Validate(int[] numbers)
    {
        // Algorithme spécifique pour vérifier la plage
    }
}
```

### 3. **Utiliser via l'interface dans le contexte**
```csharp
public class StringCalculator
{
    private readonly IValidator _validator;  // ◄─── Dépendance sur l'INTERFACE

    public StringCalculator()
    {
        _validator = new NegativeNumberValidator();  // ◄─── Peut changer !
    }

    private int SumNumbers(string numbers)
    {
        // ...
        _validator.Validate(parsedNumbers);  // ◄─── Utilise l'interface
        // ...
    }
}
```

## 🎯 **Principe clé : Dependency Inversion**

```
❌ MAUVAIS (dépendance directe) :
StringCalculator ──────► NegativeNumberValidator

✅ BON (dépendance sur abstraction) :
StringCalculator ──────► IValidator ◄────── NegativeNumberValidator
                            ▲
                            │
                     RangeValidator
```

## 🚀 **Extension future**

Avec le Strategy Pattern, on peut facilement ajouter :

```csharp
// Valider que tous les nombres sont pairs
public class EvenNumberValidator : IValidator { ... }

// Valider que la somme ne dépasse pas une limite
public class SumLimitValidator : IValidator { ... }

// Valider selon des règles métier complexes
public class BusinessRuleValidator : IValidator { ... }
```

**Sans modifier une seule ligne dans `StringCalculator` !**

## 📝 **Résumé**

L'interface `IValidator` implémente le Strategy Pattern parce que :

1. ✅ Elle définit une **interface commune** (`Validate`)
2. ✅ Plusieurs **implémentations concrètes** existent (`NegativeNumberValidator`, `RangeValidator`)
3. ✅ Le **contexte** (`StringCalculator`) dépend de l'interface, pas des implémentations
4. ✅ Les stratégies sont **interchangeables** sans modifier le client
5. ✅ Respecte **Open/Closed Principle** : ouvert à l'extension, fermé à la modification

