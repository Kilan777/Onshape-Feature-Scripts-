FeatureScript 2411;
import(path : "onshape/std/geometry.fs", version : "2411.0");

annotation { "Feature Type Name" : "Shaft Keyway" }
export const shaftKeyway = defineFeature(function(context is Context, id is Id, definition is map)
precondition
{
    annotation { "Name" : "Shaft Cylindrical Face", "Filter" : EntityType.FACE && GeometryType.CYLINDER }
    definition.shaftFace is Query;

    annotation { "Name" : "Keyway Width" }
    isLength(definition.keywayWidth, { (min) : 0.5 * millimeter, (default) : 6.0 * millimeter, (max) : 50.0 * millimeter } as LengthBounds);

    annotation { "Name" : "Keyway Depth" }
    isLength(definition.keywayDepth, { (min) : 0.2 * millimeter, (default) : 3.5 * millimeter, (max) : 25.0 * millimeter } as LengthBounds);

    annotation { "Name" : "Keyway Length" }
    isLength(definition.keywayLength, { (min) : 1.0 * millimeter, (default) : 20.0 * millimeter, (max) : 500.0 * millimeter } as LengthBounds);
}
{
    // 1. Evaluate cylinder geometry
    var surfaceDef = evSurfaceDefinition(context, {
        "face" : definition.shaftFace
    });
    var axis = surfaceDef.cylAxis;

    // 2. Evaluate face tangent plane
    var facePlane = evFaceTangentPlane(context, {
        "face" : definition.shaftFace
    });

    // Determine orientation: does local X or local Y of the tangent plane align with the shaft axis?
    var dotX = abs(dot(facePlane.x, axis.direction));
    var dotY = abs(dot(facePlane.y, axis.direction));
    var alongX = (dotX > dotY);

    var width = definition.keywayWidth;
    var length = definition.keywayLength;
    var depth = definition.keywayDepth;

    // 3. Sketch the keyway rectangle on the tangent plane
    var sketch = newSketchOnPlane(context, id + "sketchKeyway", {
        "sketchPlane" : facePlane
    });

    var corner1;
    var corner2;

    if (alongX)
    {
        // Keyway length runs along sketch X axis
        corner1 = vector(-length / 2.0, -width / 2.0);
        corner2 = vector(length / 2.0, width / 2.0);
    }
    else
    {
        // Keyway length runs along sketch Y axis
        corner1 = vector(-width / 2.0, -length / 2.0);
        corner2 = vector(width / 2.0, length / 2.0);
    }

    skRectangle(sketch, "rectKeyway", {
        "firstCorner" : corner1,
        "secondCorner" : corner2
    });
    skSolve(sketch);

    // 4. Extrude the keyway profile as a new tool body
    opExtrude(context, id + "extrudeTool", {
        "entities" : qSketchRegion(id + "sketchKeyway", true),
        "direction" : -facePlane.normal, // Extrude inward
        "endBound" : BoundingType.BLIND,
        "endDepth" : depth
    });

    // 5. Subtract keyway body from shaft body
    var shaftBody = qOwnerBody(definition.shaftFace);
    var keywayTool = qCreatedBy(id + "extrudeTool", EntityType.BODY);

    opBoolean(context, id + "subtractKeyway", {
        "tools" : keywayTool,
        "targets" : shaftBody,
        "operationType" : BooleanType.SUBTRACT
    });

    // Clean up temporary sketch body
    opDeleteBodies(context, id + "deleteSketch", {
        "entities" : qCreatedBy(id + "sketchKeyway", EntityType.BODY)
    });
});
