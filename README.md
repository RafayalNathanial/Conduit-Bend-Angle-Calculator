# Rafayal Bend Counter

A Revit plugin (Revit 2027 API) that analyzes a selected conduit run and 
reports its bend geometry.

## What it does
Select a full conduit run in Revit (straight segments + elbow/bend 
fittings), run the tool, and get:
- Total number of bends found
- A breakdown of bends by angle (e.g. 90° x 4, 45° x 2)
- The total combined bend angle across the whole run 
  (e.g. 45 + 90 + 90 = 225°)
- Element IDs for every bend, for quick reference back in the model

## Why
Useful for electrical/MEP conduit takeoffs, bend allowance calculations, 
and QA checks on conduit routing before construction documentation.

## Requirements
- Autodesk Revit 2027
- .NET 10 Runtime

## Installation
Run `RafayalBendCounterInstaller.msi`. Requires admin rights (UAC prompt) 
since it installs machine-wide. On first launch in Revit, click 
**"Always Load"** on the unsigned add-in security prompt.

## Usage
1. Select the full conduit run (segments + bend fittings) in the model
2. Add-Ins tab (or RafayalTab, if using the ribbon version) → Bend Counter
3. View the bend report
