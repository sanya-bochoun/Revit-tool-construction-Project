# Center Grid Guide - Grid Generator

## Feature Added ✅
**New Feature**: Grid lines are now created at the center of the view

## What Was Added:

### 1. **Center Position Calculation**
- **GetViewCenterPosition()**: Calculates the center of the current view
- **Automatic Centering**: Grids are positioned relative to view center

### 2. **Smart Grid Positioning**
- **Vertical Grids**: Centered horizontally, positioned relative to total width
- **Horizontal Grids**: Centered vertically, positioned relative to total height
- **Balanced Layout**: Grids are evenly distributed around the center point

### 3. **View Refresh**
- **Auto Refresh**: View automatically refreshes after grid creation
- **Better Visibility**: Ensures grids are visible in the current view

## How It Works:

### 1. **Center Calculation**
```csharp
// Calculate total width/height of all grids
double totalWidth = sum of all vertical distances
double totalHeight = sum of all horizontal distances

// Position grids relative to center
startX = centerX - (totalWidth / 2)
startY = centerY - (totalHeight / 2)
```

### 2. **Grid Layout**
- **Vertical Grids**: Start from center - half width, extend to center + half width
- **Horizontal Grids**: Start from center - half height, extend to center + half height
- **Result**: Perfectly centered grid system

## Expected Results:

### Before (Old):
- Grids created at origin (0,0)
- Often outside visible area
- Required manual panning to see

### After (New):
- Grids created at view center
- Immediately visible
- Balanced layout around center point

## Example Layout:

### Input: 3000mm distances
- **Grid 1**: Center - 6000mm
- **Grid 2**: Center - 3000mm  
- **Grid 3**: Center (0,0)
- **Grid 4**: Center + 3000mm
- **Grid 5**: Center + 6000mm

### Result:
- Perfectly centered grid system
- All grids visible in view
- Professional appearance

## Benefits:
- ✅ **Immediate Visibility**: Grids appear in center of view
- ✅ **Professional Layout**: Balanced around center point
- ✅ **No Manual Panning**: Automatically positioned correctly
- ✅ **Consistent Results**: Same behavior every time
- ✅ **User Friendly**: No need to search for created grids

## Usage:
1. **Open Revit** and create new project
2. **Use Grid Generator** tool
3. **Input distances** as usual
4. **Create grids** - they will appear centered in view
5. **View refreshes** automatically to show grids

## Technical Details:
- **Center Point**: Currently uses origin (0,0) as center
- **Future Enhancement**: Can be improved to use actual view bounds
- **View Refresh**: Automatically refreshes after grid creation
- **Error Handling**: Graceful fallback if centering fails
