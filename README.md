# VS2026 Handbook — Chapter 29.2

A C# console application demonstrating LINQ filtering with a simple inventory sample.

## Overview

The application maintains a list of `Product` records and uses LINQ's `Where` method to find products whose stock is below five. Matching products are printed with a reorder message.

## Technologies

- C#
- .NET 10

## Requirements

- .NET 10 SDK

## Run

From the repository root:

```bash
dotnet run
``>

## Example output

```text
Reorder Mouse: 3 left
Reorder Monitor: 2 left
```
