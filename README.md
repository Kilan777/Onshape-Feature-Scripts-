# Parametric Onshape FeatureScripts

A collection of 5 highly useful, fully parametric custom features for Onshape, written in **FeatureScript 2411**. These scripts automate complex modeling operations and allow you to generate custom mechanical and sheet metal parts with ease.

## Included Custom Features

### 1. ⚙️ Spur Gear (`spur_gear.fs`)
Generates a parametric spur gear body with precise involute-approximation tooth geometry.
- **Key Parameters**:
  - **Center Plane or Face**: Plane/face to sketch the gear on.
  - **Number of Teeth**: The tooth count (e.g., 18).
  - **Module (mm)**: Size metric (Pitch Diameter = module * teeth).
  - **Gear Thickness**: Extrusion thickness.

### 2. 🔩 Hex Nut (`hex_nut.fs`)
Creates standard ISO metric hex nut blanks based on nominal thread size, or custom dimensions.
- **Key Parameters**:
  - **Placement Plane**: Face/plane to place the nut.
  - **Thread Size**: Metric enum (M3, M4, M5, M6, M8, M10, M12, M16) to automatically pull standard ISO flat-to-flat and thickness dimensions.
  - **Custom Nut Size**: Toggle to override standard sizes and enter custom flat-to-flat, hole diameter, and thickness values.

### 3. 🔑 Shaft Keyway (`shaft_keyway.fs`)
Creates a standard keyway slot cut on a cylindrical shaft or inside a hub in a single click.
- **Key Parameters**:
  - **Shaft Cylindrical Face**: The shaft cylinder to place the keyway on.
  - **Keyway Width**: Slot width.
  - **Keyway Depth**: Inward depth from the cylinder surface.
  - **Keyway Length**: Cutting length.

### 4. 🕸️ Honeycomb Grill (`honeycomb_grill.fs`)
Generates a parametric honeycomb (hexagonal) ventilation or grill cutout pattern on any planar face.
- **Key Parameters**:
  - **Target Planar Face**: The face to cut the honeycomb into.
  - **Hexagon Size (F-to-F)**: Flat-to-flat width of each cell.
  - **Wall Thickness (Gap)**: The rib width between adjacent cutouts.
  - **Boundary Inset**: Margin from the outer boundary of the face.

### 5. 💨 Vent Slots (`vent_slots.fs`)
Creates a parallel linear array of rounded ventilation slot cutouts (stadium shapes) for electronic enclosures or vents.
- **Key Parameters**:
  - **Target Planar Face**: Planar face to apply the vent pattern.
  - **Slot Width & Length**: Dimensions of each slot.
  - **Slot Spacing**: Center-to-center spacing of slots.
  - **Slot Count**: Number of slots in the array.
  - **Rotation Angle**: Angular orientation of the array.

---

## How to Import and Use in Onshape

To use these scripts in your own Onshape documents, follow these simple steps:

### Option A: Import via GitHub Link (Recommended)
1. In your Onshape workspace, open any **Part Studio**.
2. Click the **`+ Add custom features`** button at the far right of the toolbar.
3. In the search box, paste the URL of this GitHub repository: `https://github.com/Kilan777/Onshape-Feature-Scripts-`
4. Onshape will locate the repository and list the 5 custom features.
5. Click on each feature (e.g. **Spur Gear**, **Hex Nut**, etc.) to add it to your toolbar. They will now appear next to your standard features (Extrude, Fillet) and can be used in any document!

### Option B: Create Feature Studios
1. In your Onshape document, click the **`+`** icon in the bottom-left corner and select **`Create feature studio`**.
2. Delete any default code generated in the Feature Studio tab.
3. Open the corresponding `.fs` file from this repository, copy its entire contents, and paste it into the Feature Studio tab.
4. Onshape will compile the script automatically. You can now switch back to your **Part Studio** tab, and the new custom feature will appear in your toolbar.
