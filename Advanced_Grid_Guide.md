# Advanced Grid Generator - User Guide

## Features ✅

### 1. **Input Parameters Dialog**
- **Start Point**: Set X and Y coordinates for grid origin
- **Vertical Distances**: Input distances between vertical grid lines (1-2, 2-3, 3-4, 4-5)
- **Horizontal Distances**: Input distances between horizontal grid lines (A-B, B-C, C-D, D-E, E-F)

### 2. **Grid Tag Position Settings**
- **Vertical Grid Tags**: Choose between "Top" or "Bottom" position
- **Horizontal Grid Tags**: Choose between "Left" or "Right" position

### 3. **Grid Creation Options**
- **Create Vertical Grids**: Generate vertical grid lines (1, 2, 3, 4, 5)
- **Create Horizontal Grids**: Generate horizontal grid lines (A, B, C, D, E, F)
- **Create All Grids**: Generate both vertical and horizontal grid lines

## How to Use:

### Step 1: Open Revit
1. Open Autodesk Revit 2021
2. Create a new project or open an existing project

### Step 2: Access the Tool
1. Go to the **pyRevit** tab (or the tab where the add-in is installed)
2. Click **"Grid Generator"**

### Step 3: Input Parameters
1. **Input Dialog** will appear with the following sections:
   - **Start Point**: Enter X and Y coordinates (default: 0.00, 0.00)
   - **Vertical Grid Distances**: Enter distances for 1-2, 2-3, 3-4, 4-5
   - **Horizontal Grid Distances**: Enter distances for A-B, B-C, C-D, D-E, E-F
   - **Grid Tag Position**: Select tag positions for vertical and horizontal grids

2. **Default Values** (based on your image):
   - Vertical: 3.00, 2.20, 3.00, 2.80
   - Horizontal: 4.10, 3.20, 3.10, 1.30, 0.30

### Step 4: Select Grid Type
1. Choose from three options:
   - **Create Vertical Grids**: Creates grid lines 1, 2, 3, 4, 5
   - **Create Horizontal Grids**: Creates grid lines A, B, C, D, E, F
   - **Create All Grids**: Creates both vertical and horizontal grid lines

### Step 5: Verify Results
- Grid lines should be created in Revit
- Grid tags should appear in the selected positions
- Distances should match your input values

## Expected Results:

### Vertical Grid Lines:
- **Grid 1**: X = 0.00
- **Grid 2**: X = 3.00
- **Grid 3**: X = 5.20
- **Grid 4**: X = 8.20
- **Grid 5**: X = 11.00

### Horizontal Grid Lines:
- **Grid A**: Y = 0.00
- **Grid B**: Y = 4.10
- **Grid C**: Y = 7.30
- **Grid D**: Y = 10.40
- **Grid E**: Y = 11.70
- **Grid F**: Y = 12.00

## Tag Position Options:

### Vertical Grid Tags:
- **Top**: Tags appear above the grid lines
- **Bottom**: Tags appear below the grid lines

### Horizontal Grid Tags:
- **Left**: Tags appear to the left of the grid lines
- **Right**: Tags appear to the right of the grid lines

## Troubleshooting:

### If the tool doesn't work:
1. **Restart Revit** - Close and reopen Revit
2. **Check Add-in** - Go to Manage → Add-ins to verify installation
3. **Verify Files** - Ensure DLL and .addin files are in correct locations

### If input dialog doesn't appear:
1. **Check WPF Runtime** - Ensure WPF is properly installed
2. **Check .NET Framework** - Ensure .NET Framework 4.8 is installed
3. **Check Permissions** - Ensure Revit has proper permissions

## File Locations:
- **Add-in File**: `C:\Users\eak\AppData\Roaming\Autodesk\Revit\Addins\2021\RevitStructureTools.addin`
- **DLL File**: `C:\Users\eak\Desktop\revitProject\bin\Debug\RevitStructureTools.dll`

## Benefits:
- ✅ **Custom Input**: Enter your own grid distances
- ✅ **Tag Position Control**: Choose where grid tags appear
- ✅ **English Interface**: All text in English
- ✅ **User-Friendly**: Easy-to-use dialog interface
- ✅ **Flexible**: Create vertical, horizontal, or all grids
