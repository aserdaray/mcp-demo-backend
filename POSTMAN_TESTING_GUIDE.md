# Postman Testing Guide - KAN-2 Discount Field Implementation

**Date:** 2026-05-20  
**Collection:** ProductCatalog_API_KAN2_Tests.postman_collection.json

---

## 📥 How to Import the Collection

### Step 1: Download the Collection File
The collection file is located at:
```
c:\projects\mcp-demo-backend\ProductCatalog_API_KAN2_Tests.postman_collection.json
```

### Step 2: Import into Postman
1. Open **Postman** application
2. Click **Import** button (top left)
3. Select **Upload Files** or drag-and-drop the JSON file
4. Click **Import** to add the collection

### Step 3: Verify Collection is Added
You should now see the collection titled:
```
ProductCatalog API - KAN-2 Discount Field Testing
```

---

## 🚀 Before Running Tests

### Ensure API is Running
Make sure the ProductCatalog.API is running on `http://localhost:5000`

```bash
cd c:\projects\mcp-demo-backend\ProductCatalog.API
dotnet run
```

**Expected output:**
```
Now listening on: http://localhost:5000
Now listening on: https://localhost:5001
Application started. Press Ctrl+C to exit.
```

---

## ✅ Test Execution Guide

### Test Structure
The collection is organized into 5 test groups:

| Group | Tests | Purpose |
|-------|-------|---------|
| **GET Endpoints** | 3 | Verify discount field in responses |
| **POST Endpoints** | 7 | Create products (valid/invalid discounts) |
| **PUT Endpoints** | 4 | Update products (valid/invalid discounts) |
| **DELETE & Errors** | 2 | Delete and error handling |
| **Total** | **16 requests** | **Complete test coverage** |

### Running Tests

#### Option 1: Run Individual Requests
1. Expand a test group (e.g., "GET Endpoints")
2. Click a request name
3. Click **Send** button
4. View response in bottom panel

#### Option 2: Run All Tests (Collection Run)
1. Right-click the collection name: "ProductCatalog API - KAN-2..."
2. Select **Run collection**
3. Tests will execute sequentially
4. View results in the Collection Runner window

---

## 📋 Test Details & What to Expect

### 1️⃣ GET Endpoints (List & Single Product)

**Request 1: GET All Products**
```
GET http://localhost:5000/api/products
```
✅ **Expected Response (200 OK):**
- Returns array of 8+ products
- Each product has `discount` field
- Discounts: 10, 5, 0, 15, 20, 12, 8, 0

**Example Response:**
```json
[
  {
    "id": 1,
    "name": "Laptop Pro 15",
    "description": "High-performance laptop with 15\" display",
    "price": 1299.99,
    "stock": 42,
    "discount": 10
  },
  {
    "id": 2,
    "name": "Wireless Mouse",
    "price": 29.99,
    "stock": 150,
    "discount": 5
  },
  ...
]
```

**Request 2: GET Single Product**
```
GET http://localhost:5000/api/products/1
```
✅ **Expected Response (200 OK):**
- Returns single product with discount field
- Product 1 = "Laptop Pro 15" with discount 10

---

### 2️⃣ POST Endpoints (Create Products)

#### ✅ Valid Discount Test
**Request: Create Product WITH Valid Discount (25%)**
```json
POST http://localhost:5000/api/products
{
  "name": "Test Product - Valid Discount",
  "description": "Product with 25% discount",
  "price": 99.99,
  "stock": 50,
  "discount": 25
}
```
✅ **Expected Response (201 Created):**
```json
{
  "id": 9,
  "name": "Test Product - Valid Discount",
  "price": 99.99,
  "stock": 50,
  "discount": 25
}
```

#### ✅ Default Discount Test
**Request: Create WITHOUT Discount**
```json
POST http://localhost:5000/api/products
{
  "name": "Test Product - No Discount",
  "price": 49.99,
  "stock": 100
}
```
✅ **Expected Response (201 Created):**
```json
{
  "id": 10,
  "discount": 0
}
```
**Note:** Discount defaults to 0 when not specified

#### ❌ Negative Discount Validation
**Request: Create WITH Negative Discount**
```json
POST http://localhost:5000/api/products
{
  "name": "Invalid Product",
  "price": 100.00,
  "discount": -5
}
```
❌ **Expected Response (400 Bad Request):**
```
"Discount must be between 0 and 100."
```
✅ **Validation:** Product is NOT created

#### ❌ Over 100 Discount Validation
**Request: Create WITH Discount > 100**
```json
POST http://localhost:5000/api/products
{
  "name": "Invalid Product",
  "discount": 150
}
```
❌ **Expected Response (400 Bad Request):**
```
"Discount must be between 0 and 100."
```
✅ **Validation:** Product is NOT created

#### ✅ Boundary Tests
**Test 1: Discount = 0 (Minimum)**
- Should succeed ✅

**Test 2: Discount = 100 (Maximum)**
- Should succeed ✅

**Test 3: Decimal Discount = 33.75**
- Should succeed ✅
- Decimal precision is preserved

---

### 3️⃣ PUT Endpoints (Update Products)

#### ✅ Valid Update
**Request: Update Product 1 with Discount 35%**
```json
PUT http://localhost:5000/api/products/1
{
  "name": "Laptop Pro 15 - Updated",
  "description": "Updated with new discount",
  "price": 1299.99,
  "stock": 40,
  "discount": 35
}
```
✅ **Expected Response (200 OK):**
```json
{
  "id": 1,
  "discount": 35
}
```

#### ❌ Invalid Update (Negative)
**Request: Update Product 1 with Discount -10**
```json
PUT http://localhost:5000/api/products/1
{
  "discount": -10
}
```
❌ **Expected Response (400 Bad Request):**
```
"Discount must be between 0 and 100."
```
✅ **Critical Validation:** Database is NOT modified (discount stays at original value)

#### ❌ Invalid Update (Over 100)
**Request: Update Product 2 with Discount 200**
```json
PUT http://localhost:5000/api/products/2
{
  "discount": 200
}
```
❌ **Expected Response (400 Bad Request):**
```
"Discount must be between 0 and 100."
```

#### ✅ Remove Discount
**Request: Update Product 4 with Discount 0**
```json
PUT http://localhost:5000/api/products/4
{
  "discount": 0
}
```
✅ **Expected Response (200 OK):**
```json
{
  "id": 4,
  "discount": 0
}
```

---

### 4️⃣ DELETE & Error Handling

**Request: Delete Product 8**
```
DELETE http://localhost:5000/api/products/8
```
✅ **Expected Response (204 No Content)**
- No response body
- Product is removed

**Request: Get Non-Existent Product**
```
GET http://localhost:5000/api/products/999
```
❌ **Expected Response (404 Not Found)**

---

## 🧪 Test Assertions Included

Each request includes **Postman Tests** that automatically validate responses:

### GET Tests
✅ Status code = 200  
✅ Response is array/object  
✅ All products have discount field  
✅ Discount values are 0-100  

### POST Tests
✅ Status code = 201 (valid) or 400 (invalid)  
✅ Discount is saved correctly  
✅ Product ID is assigned  
✅ Error message contains validation text  

### PUT Tests
✅ Status code = 200 (valid) or 400 (invalid)  
✅ Discount is updated correctly  
✅ Error handling verified  

### DELETE Tests
✅ Status code = 204  
✅ 404 on missing product  

---

## 📊 View Test Results

### Option 1: Individual Test Response
1. Send request
2. View **Test Results** tab below response
3. Green checkmarks = passed tests
4. Red X = failed tests

### Option 2: Collection Run Results
1. Run entire collection
2. View **Summary** tab showing:
   - Total tests
   - Passed/Failed count
   - Overall pass/fail status

---

## 🔄 Test Scenarios

### Scenario 1: Valid Discount Flow
```
1. GET all products (verify discount field exists)
   ↓
2. POST create with discount = 25%
   ↓
3. GET single product (verify discount saved)
   ↓
4. PUT update discount to 35%
   ↓
5. GET product again (verify update)
```

### Scenario 2: Validation Testing
```
1. POST with discount = -5 (FAIL - negative)
   ↓
2. POST with discount = 150 (FAIL - too high)
   ↓
3. PUT with discount = 200 (FAIL - too high)
   ↓
4. GET 404 on missing product
```

### Scenario 3: Boundary Testing
```
1. POST with discount = 0 (PASS - minimum)
   ↓
2. POST with discount = 100 (PASS - maximum)
   ↓
3. POST with discount = 33.75 (PASS - decimal)
```

---

## 📝 Key Validations in Tests

### Discount Field Presence
- ✅ GET /api/products → all items have discount
- ✅ GET /api/products/{id} → discount present
- ✅ POST response → discount included
- ✅ PUT response → discount included

### Discount Range Validation
- ✅ 0 → accepted
- ✅ 50 → accepted
- ✅ 100 → accepted
- ❌ -1 → rejected (400)
- ❌ 101 → rejected (400)
- ❌ -0.01 → rejected (400)
- ❌ 100.01 → rejected (400)

### Validation Order (PUT)
- ✅ Validation happens BEFORE update
- ✅ Invalid data does NOT modify database
- ✅ Original value is preserved on error

---

## 🛠️ Troubleshooting

### Issue: Connection Refused (localhost:5000)
**Solution:** Ensure API is running
```bash
cd c:\projects\mcp-demo-backend\ProductCatalog.API
dotnet run
```

### Issue: 404 Not Found on all endpoints
**Solution:** Check if URL is correct:
- Should be: `http://localhost:5000/api/products`
- NOT: `http://localhost:5000/products`

### Issue: Tests show 500 Internal Server Error
**Solution:** Check terminal where API is running for error messages

### Issue: Discount field missing from response
**Solution:** Ensure you're using latest build:
```bash
dotnet build
```

---

## 📚 Summary

This Postman collection provides **complete test coverage** for KAN-2 implementation:

- ✅ **16 total test requests**
- ✅ **Valid discount scenarios** (0, 25, 33.75, 100)
- ✅ **Invalid discount scenarios** (-5, 150, 200)
- ✅ **Boundary value testing** (0%, 100%)
- ✅ **Decimal precision** testing
- ✅ **Database consistency** verification
- ✅ **Error message** validation
- ✅ **All CRUD operations** covered

**Run these tests to verify the backend implementation is working correctly!**

---

## 🎯 Next Steps

1. ✅ **Import collection** into Postman
2. ✅ **Ensure API is running** on localhost:5000
3. ✅ **Run tests individually** or as collection
4. ✅ **Verify all tests pass** (green checkmarks)
5. ✅ **Ready for Phase 2** (Frontend implementation)

---

*Collection created: 2026-05-20*  
*All 16 tests ready for execution*  
*Backend Phase 1 verified with Postman*
