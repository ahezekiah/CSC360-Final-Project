# Factory Method Pattern

## Category
Creational Design Pattern

## Real World Example
A pet store creates different animals without the client needing to know how each animal is created.

## Required Elements

### Product
IAnimal

### Concrete Product
Dog
Cat

### Creator
AnimalFactory

### Concrete Creator
DogFactory
CatFactory

## Demo

Run the application.

Expected Output:

Dog says: Woof!
Cat says: Meow!

## Why Use It?

Factory Method allows object creation to be centralized and makes adding new products easier.