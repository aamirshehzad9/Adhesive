#!/bin/bash
# AdhesiveERP - Setup and Run Commands

echo "=== AdhesiveERP Setup Script ==="
echo ""

# Step 1: Restore packages
echo "Step 1: Restoring NuGet packages..."
dotnet restore

# Step 2: Build
echo ""
echo "Step 2: Building project..."
dotnet build

# Step 3: Check if EF Tools are installed
echo ""
echo "Step 3: Checking EF Core tools..."
dotnet ef --version
if [ $? -ne 0 ]; then
    echo "Installing dotnet-ef tool..."
    dotnet tool install --global dotnet-ef
fi

# Step 4: Create migration
echo ""
echo "Step 4: Creating initial migration..."
dotnet ef migrations add InitialCreate --project .

# Step 5: Apply migration
echo ""
echo "Step 5: Applying migration to database..."
dotnet ef database update --project .

# Step 6: Run tests
echo ""
echo "Step 6: Running tests..."
dotnet test

echo ""
echo "=== Setup Complete ==="
echo "To run the API: dotnet run --project ."
echo "Then open: http://localhost:5000/swagger"
