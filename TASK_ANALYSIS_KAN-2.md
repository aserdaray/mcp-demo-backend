# Task Analysis: KAN-2 - Add Product Discount Field to API and Frontend

**Date:** 2026-05-20  
**Project:** ProductCatalog  
**Status:** In Analysis  
**Assigned:** Unassigned

---

## Executive Summary

This document provides a detailed analysis of Jira issue **KAN-2** which requires adding a discount field to the Product Catalog system. The task encompasses both backend (ASP.NET Core API) and frontend changes with comprehensive validation and testing requirements.

**Focus:** Backend implementation (Phase 1)  
**Scope:** Product model enhancement, validation logic, database updates, and unit tests

---

## Current Project State

### Architecture Overview
- **Backend:** ASP.NET Core 10 REST API
- **Database:** Entity Framework Core with SQLite/local DB
- **Testing Framework:** xUnit
- **API Pattern:** Standard REST CRUD operations on Products

### Current Product Model
```csharp
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }
}
```

**Observation:** No discount field currently exists.

### Current ProductsController
- **Methods:** GetAll, GetById, Create, Update, Delete
- **Current Update Logic:** Updates Name, Description, Price, Stock
- **No validation:** Currently accepts all values without validation
- **Location:** `ProductCatalog.API/Controllers/ProductsController.cs`

### Current Testing
- **Framework:** xUnit
- **Test File:** `ProductCatalog.API.Tests/UnitTest1.cs`
- **Coverage:** Basic CRUD tests (GetAll, GetById, Create, Update, Delete)
- **Current Tests:** ProductsControllerTests class with existing test methods

### Database Context
- **Location:** `ProductCatalog.API/Data/AppDbContext.cs`
- **Current:** Simple DbSet<Product> with no custom configurations
- **Migration Status:** Not visible in current workspace structure

---

## Task Requirements Analysis

### Acceptance Criteria Breakdown

| Criterion | Status | Effort | Priority |
|-----------|--------|--------|----------|
| Accept `discount` field (decimal 0-100) in Create/Update | ❌ TODO | HIGH | P1 |
| Return discount in product responses | ❌ TODO | LOW | P1 |
| Validate discount: only 0-100 allowed | ❌ TODO | MEDIUM | P1 |
| Implement `IsDiscountValid()` method | ❌ TODO | LOW | P1 |
| Frontend form with discount input | ❌ TODO (Phase 2) | MEDIUM | P2 |
| Display discount in ProductList | ❌ TODO (Phase 2) | LOW | P2 |
| Server-side validation tests | ❌ TODO | MEDIUM | P1 |
| Client-side validation tests | ❌ TODO (Phase 2) | MEDIUM | P2 |

---

## Backend Implementation Plan

### Phase 1: Core Model & Validation

#### 1.1 Update Product Model
**File:** `ProductCatalog.API/Models/Product.cs`

**Changes:**
- Add `Discount` property: `public decimal Discount { get; set; } = 0;`
- Add `IsDiscountValid()` validation method

**Updated Model:**
```csharp
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public decimal Discount { get; set; } = 0; // NEW
    
    // NEW - Validation method
    public bool IsDiscountValid() => Discount >= 0 && Discount <= 100;
}
```

**Impact:**
- Non-breaking change (default value = 0)
- Existing products unaffected
- Requires database migration

#### 1.2 Update ProductsController
**File:** `ProductCatalog.API/Controllers/ProductsController.cs`

**Changes Required:**

1. **Create Method:**
   - Add discount validation before saving
   - Return 400 Bad Request if invalid
   
2. **Update Method:**
   - Add `existing.Discount = product.Discount;` assignment
   - Add discount validation

**Updated Methods:**
```csharp
[HttpPost]
public async Task<IActionResult> Create([FromBody] Product product)
{
    product.Id = 0;
    
    // NEW - Validation
    if (!product.IsDiscountValid())
        return BadRequest("Discount must be between 0 and 100");
    
    db.Products.Add(product);
    await db.SaveChangesAsync();
    return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
}

[HttpPut("{id}")]
public async Task<IActionResult> Update(int id, [FromBody] Product product)
{
    var existing = await db.Products.FindAsync(id);
    if (existing is null) return NotFound();

    existing.Name = product.Name;
    existing.Description = product.Description;
    existing.Price = product.Price;
    existing.Stock = product.Stock;
    existing.Discount = product.Discount; // NEW
    
    // NEW - Validation
    if (!existing.IsDiscountValid())
        return BadRequest("Discount must be between 0 and 100");

    await db.SaveChangesAsync();
    return Ok(existing);
}
```

**Impact:**
- API responses will now include `discount` field
- Validation prevents invalid data
- No breaking changes to existing endpoints

### Phase 2: Testing

#### 2.1 Unit Tests for IsDiscountValid()
**File:** `ProductCatalog.API.Tests/UnitTest1.cs` (or new test class)

**Test Cases:**
```csharp
// Valid cases
- IsDiscountValid(0) → true
- IsDiscountValid(50) → true
- IsDiscountValid(100) → true

// Invalid cases
- IsDiscountValid(-1) → false
- IsDiscountValid(-0.01) → false
- IsDiscountValid(100.01) → false
- IsDiscountValid(101) → false
- IsDiscountValid(1000) → false
```

#### 2.2 Integration Tests for Create/Update
**Test Cases:**
- Create with valid discount → 201 Created
- Create with invalid discount (negative) → 400 Bad Request
- Create with invalid discount (>100) → 400 Bad Request
- Update with valid discount → 200 OK
- Update with invalid discount → 400 Bad Request
- GetAll/GetById returns discount field → 200 OK with discount in payload

### Phase 3: Database & Seed Data

#### 3.1 Database Migration (if using Migrations)
- Add `Discount decimal` column to Products table
- Set default value to 0

#### 3.2 Seed Data Updates
**Location:** Program.cs or DbInitializer (if exists)
- Update existing seed data with sample discount values
- Example: "Product 1" → Discount = 10, "Product 2" → Discount = 0, etc.

---

## Implementation Timeline

### Estimated Effort (Backend Only - Phase 1)

| Task | Effort | Dependency |
|------|--------|------------|
| Add Discount property to Product model | 5 min | None |
| Add IsDiscountValid() method | 10 min | Model change |
| Update ProductsController Create/Update | 15 min | Model change |
| Add validation tests | 30 min | Controller change |
| Database migration & seed data | 20 min | Model change |
| **Total** | **~80 minutes** | Sequential |

---

## Files to Modify (Backend Phase 1)

| File | Changes | Priority |
|------|---------|----------|
| `ProductCatalog.API/Models/Product.cs` | Add Discount property + IsDiscountValid() | P1 |
| `ProductCatalog.API/Controllers/ProductsController.cs` | Add validation in Create/Update | P1 |
| `ProductCatalog.API.Tests/UnitTest1.cs` | Add validation tests | P1 |
| `ProductCatalog.API/Data/AppDbContext.cs` | (Optional) Add model configurations | P2 |
| `ProductCatalog.API/Program.cs` | (Optional) Update seed data | P2 |

---

## Risk Assessment

### Low Risk ✅
- Adding property with default value (0)
- Property is optional in API requests
- Existing data unaffected
- Validation logic simple and isolated

### Considerations ⚠️
- **Database Migration:** Required if using code-first migrations
- **API Contract:** Responses will include new field (backward compatible)
- **Serialization:** EF Core/System.Text.Json should handle decimal correctly

---

## API Contract Changes

### Before Implementation
```json
POST /api/products
{
  "name": "Laptop",
  "description": "High Performance",
  "price": 1500.00,
  "stock": 5
}

Response: 201 Created
{
  "id": 1,
  "name": "Laptop",
  "description": "High Performance",
  "price": 1500.00,
  "stock": 5
}
```

### After Implementation
```json
POST /api/products
{
  "name": "Laptop",
  "description": "High Performance",
  "price": 1500.00,
  "stock": 5,
  "discount": 10  // NEW OPTIONAL FIELD
}

Response: 201 Created
{
  "id": 1,
  "name": "Laptop",
  "description": "High Performance",
  "price": 1500.00,
  "stock": 5,
  "discount": 10  // NEW FIELD IN RESPONSE
}

// Invalid request example:
POST /api/products
{
  "name": "Laptop",
  "discount": 150  // INVALID
}

Response: 400 Bad Request
{
  "message": "Discount must be between 0 and 100"
}
```

---

## Validation Rules

### Discount Field Constraints
- **Type:** decimal
- **Default:** 0
- **Min Value:** 0 (inclusive)
- **Max Value:** 100 (inclusive)
- **Nullable:** No
- **Validation Location:** Both controller (server-side) and frontend (client-side - Phase 2)

### Validation Method Logic
```csharp
public bool IsDiscountValid()
{
    return Discount >= 0m && Discount <= 100m;
}
```

---

## Testing Strategy

### Unit Tests (IsDiscountValid Method)
```
✓ Test boundary: 0 (minimum valid)
✓ Test boundary: 100 (maximum valid)
✓ Test middle value: 50 (typical valid)
✓ Test negative: -1 (invalid)
✓ Test over 100: 101 (invalid)
✓ Test decimal precision: 50.5 (valid)
✓ Test precision over 100: 100.01 (invalid)
```

### Integration Tests (API Endpoints)
```
✓ POST /api/products with valid discount → 201
✓ POST /api/products with invalid discount → 400
✓ PUT /api/products/{id} with valid discount → 200
✓ PUT /api/products/{id} with invalid discount → 400
✓ GET /api/products returns discount field → 200 with discount
✓ GET /api/products/{id} returns discount field → 200 with discount
```

---

## Next Steps (Recommended Order)

1. **Implement Model Changes** → Run code to verify compilation
2. **Implement Controller Changes** → Add validation logic
3. **Add Validation Tests** → Ensure logic works correctly
4. **Update Database** → Migration or manual schema update
5. **Manual Testing** → Test endpoints with Postman/curl
6. **Code Review** → Before merging to main branch

---

## Frontend Phase 2 (Not in scope for this analysis but documented)

**Files to modify (Phase 2):**
- Update Product TypeScript interface
- Add discount field to ProductForm component
- Add discount column to ProductList
- Add form validation (0-100)
- Add validation tests

---

## Appendix: Current Test Structure

**Current Tests in UnitTest1.cs:**
- ✅ GetAll_ReturnsOkWithAllProducts
- ✅ GetById_WhenMissing_ReturnsNotFound
- ✅ Create_AssignsId_AndReturnsCreatedAtAction
- ✅ Update updates fields and returns Ok
- ✅ Delete removes product and returns NoContent

**New Tests to Add:**
- ❌ IsDiscountValid_WithValidValues_ReturnsTrue
- ❌ IsDiscountValid_WithInvalidValues_ReturnsFalse
- ❌ Create_WithInvalidDiscount_ReturnsBadRequest
- ❌ Update_WithInvalidDiscount_ReturnsBadRequest
- ❌ GetAll_ReturnsProductsWithDiscountField
- ❌ Create_WithValidDiscount_ReturnsCreatedWithDiscount

---

## Notes

- This analysis focuses on **Phase 1 (Backend)** implementation
- All changes maintain **backward compatibility**
- Database migration required if using EF Core migrations
- No existing functionality will be broken
- Ready to proceed with implementation upon approval

---

*Analysis completed by: GitHub Copilot*  
*Next action: Begin implementation of Phase 1 Backend Changes*
