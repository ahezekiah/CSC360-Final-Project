# CSC360-Final-Project

# Design Patterns Final Project

## Overview

This project demonstrates three different design patterns in C#, with one pattern selected from each major category:

* **Factory Method** (Creational)
* **Adapter** (Structural)
* **Observer** (Behavioral)

The goal of this project is to show an understanding of how design patterns improve software flexibility, maintainability, and scalability through practical examples that can be demonstrated during a live presentation.

---

# Factory Method Pattern

## Category

Creational Design Pattern

## Why It Was Chosen

Factory Method is a simple and effective way to demonstrate object creation. Instead of creating objects directly with the `new` keyword throughout the application, object creation is handled by factory classes.

## Pattern Components

### Product

`IAnimal`

Defines the behavior that all animal objects must implement.

### Concrete Products

`Dog`
`Cat`

Implement the `IAnimal` interface.

### Creator

`AnimalFactory`

Defines the factory method used to create animals.

### Concrete Creators

`DogFactory`
`CatFactory`

Create specific animal objects.

## Real-World Example

A pet store can create different animals without the customer needing to know how each animal is constructed.

## Demo Explanation

Factory Method is a Creational Pattern because it handles object creation. The `AnimalFactory` creates `Dog` and `Cat` objects without the client needing to know the exact implementation.

### Expected Output

```text
Dog says: Woof!
Cat says: Meow!
```

## Benefits

* Reduces coupling between client code and concrete classes.
* Makes adding new animal types easier.
* Centralizes object creation logic.

---

# Adapter Pattern

## Category

Structural Design Pattern

## Why It Was Chosen

Adapter demonstrates how incompatible classes can work together without modifying existing code.

## Pattern Components

### Target Interface

`IPhoneCharger`

Defines the interface expected by the client.

### Adaptee

`OldCharger`

An existing class that uses a different interface.

### Adapter

`ChargerAdapter`

Converts calls from the target interface into calls that the adaptee understands.

### Client

`Program`

Uses the adapter instead of directly using the old charger.

## Real-World Example

An adapter allows an old phone charger to work with a newer phone that expects a different charging interface.

## Demo Explanation

Adapter is a Structural Pattern because it connects incompatible classes. The old charger does not match the phone interface, so the adapter translates between them.

### Expected Output

```text
Charging with old charger.
```

## Benefits

* Reuses existing code.
* Avoids modifying legacy systems.
* Allows incompatible interfaces to work together.

---

# Observer Pattern

## Category

Behavioral Design Pattern

## Why It Was Chosen

Observer demonstrates communication between objects while keeping them loosely coupled.

## Pattern Components

### Subject

`Teacher`

Maintains a list of observers and sends notifications.

### Observer Interface

`IObserver`

Defines the update behavior for observers.

### Concrete Observer

`Student`

Receives notifications from the subject.

## Real-World Example

Students subscribe to announcements from a teacher. Whenever the teacher posts an announcement, all students automatically receive the update.

## Demo Explanation

Observer is a Behavioral Pattern because it manages communication between objects. The teacher notifies all subscribed students whenever an announcement is made.

### Expected Output

```text
Amanda received: Exam is Friday!
John received: Exam is Friday!
```

## Benefits

* Supports one-to-many communication.
* Reduces dependencies between classes.
* Makes it easy to add additional observers.

---

# Conclusion

This project demonstrates one design pattern from each major category:

| Category   | Pattern        |
| ---------- | -------------- |
| Creational | Factory Method |
| Structural | Adapter        |
| Behavioral | Observer       |

Each pattern follows the required design pattern structure, includes all essential components, and provides a simple demonstration that can be presented in under five minutes.

These patterns were selected because they clearly demonstrate the purpose of their respective categories while remaining easy to understand and explain during a live demo.
