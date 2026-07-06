# Inventory Manager - Database Schema Notes

## 1. Products Table
* **Id**: INT PRIMARY KEY
* **Name**: TEXT
* **Price**: DECIMAL
* **CategoryId**: INT (Foreign Key)

## 2. Categories Table
* **Id**: INT PRIMARY KEY
* **Name**: TEXT

*Note: The relationship is One-to-Many. One Category can have Multiple Products.*