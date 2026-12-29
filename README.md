## Part 01 — Theoretical Questions

### Q1: Overloading, Overriding, and Binding

**a) What is the difference between Method Overloading and Method Overriding?**
* **Method Overloading (Compile-time Polymorphism):** Defining multiple methods in the **same class** with the **same name** but different parameter lists (number, type, or order of parameters). It is resolved at compile time.
* **Method Overriding (Run-time Polymorphism):** Redefining a method from a **base class** in a **derived class** with the **exact same signature** (name and parameters) using `virtual` in the base class and `override` in the derived class. It is resolved at runtime.

**b) What is the difference between Static Binding and Dynamic Binding?**
* **Static Binding (Early Binding):** The method call is resolved at **compile time** based on the variable's **declared (reference) type** (e.g., normal methods, static methods, and overloaded methods).
* **Dynamic Binding (Late Binding):** The method call is resolved at **runtime** based on the **actual object type** in memory (e.g., `virtual` and `override` methods).

---

### Q2: Sealed Classes and Methods

**a) What is the purpose of the `sealed` keyword when applied to a class?**
The `sealed` keyword prevents any other class from **inheriting** from that class. It is used to lock down the class hierarchy for security, design integrity, or optimization reasons.

**b) What is the difference between a sealed class and a sealed method?**
* **Sealed Class:** Cannot be inherited at all by any other class (no subclasses can be created from it).
* **Sealed Method:** Applied to an **overridden** method (`sealed override`) inside a derived class; it allows the class itself to still be inherited, but **stops further derived classes** from overriding that specific method.

**c) Can a sealed method be overridden? Why?**
**No.** A sealed method cannot be overridden by any further subclasses because the `sealed` modifier explicitly locks that method's implementation at the current level of the inheritance hierarchy, preventing any child class from modifying its behavior.
```[cite: 1]
