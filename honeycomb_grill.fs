FeatureScript 2411;
import(path : "onshape/std/geometry.fs", version : "2411.0");

annotation { "Feature Type Name" : "Honeycomb Grill" }
export const honeycombGrill = defineFeature(function(context is Context, id is Id, definition is map)
precondition
{
    annotation { "Name" : "Target Planar Face", "Filter" : EntityType.FACE }
    definition.targetFace is Query;

    annotation { "Name" : "Hexagon Size (F-to-F)" }
    isLength(definition.hexSize, { (min) : 1.0 * millimeter, (default) : 8.0 * millimeter, (max) : 100.0 * millimeter } as LengthBounds);

    annotation { "Name" : "Wall Thickness (Gap)" }
    isLength(definition.wallThickness, { (min) : 0.5 * millimeter, (default) : 2.0 * millimeter, (max) : 50.0 * millimeter } as LengthBounds);

    annotation { "Name" : "Boundary Inset" }
    isLength(definition.inset, { (min) : 0.0 * millimeter, (default) : 5.0 * millimeter, (max) : 100.0 * millimeter } as LengthBounds);
}
{
    var hexSize = definition.hexSize;
    var wallThickness = definition.wallThickness;
    var inset = definition.inset;

    // 1. Get face plane and local coordinate system
    var facePlane = evFaceTangentPlane(context, {
        "face" : definition.targetFace
    });

    var csys = coordSystem(facePlane.origin, facePlane.x, facePlane.normal);

    // 2. Evaluate face bounding box in local coordinate system
    var bbox = evBox3d(context, {
        "topology" : definition.targetFace,
        "tight" : true,
        "cSys" : csys
    });

    var xMin = bbox.minCorner[0];
    var xMax = bbox.maxCorner[0];
    var yMin = bbox.minCorner[1];
    var yMax = bbox.maxCorner[1];

    // Total flat-to-flat distance of cell spacing
    var spacing = hexSize + wallThickness;
    var dx = spacing * sqrt(3.0) / 2.0;
    var dy = spacing;

    var xStart = xMin + inset;
    var xEnd = xMax - inset;
    var yStart = yMin + inset;
    var yEnd = yMax - inset;

    // Hexagon circumradius
    var rHex = hexSize / sqrt(3.0);

    var sketch = newSketchOnPlane(context, id + "sketchGrill", {
        "sketchPlane" : facePlane
    });

    var count = 0;
    // Iterate columns and rows to generate grid
    var col = 0;
    for (var x = xStart; x < xEnd; x += dx)
    {
        for (var y = yStart; y < yEnd; y += dy)
        {
            var cx = x;
            var cy = y;
            if (col % 2 == 1)
            {
                cy += dy / 2.0;
            }

            // Draw a single hexagon centered at (cx, cy)
            var vertices = [];
            for (var k = 0; k < 6; k += 1)
            {
                var angle = k * 60.0 * degree;
                vertices = append(vertices, vector(cx + rHex * cos(angle), cy + rHex * sin(angle)));
            }

            var hexId = "hex_" ~ col ~ "_" ~ count;
            for (var k = 0; k < 6; k += 1)
            {
                skLineSegment(sketch, hexId ~ "_line" ~ k, {
                    "start" : vertices[k],
                    "end" : vertices[(k + 1) % 6]
                });
            }
            count += 1;
        }
        col += 1;
    }

    if (count > 0)
    {
        skSolve(sketch);

        // 3. Extrude all hexagons as tool bodies
        opExtrude(context, id + "extrudeTools", {
            "entities" : qSketchRegion(id + "sketchGrill", true),
            "direction" : -facePlane.normal, // Extrude inward
            "endBound" : BoundingType.THROUGH_ALL
        });

        // 4. Subtract from target body
        var targetBody = qOwnerBody(definition.targetFace);
        var tools = qCreatedBy(id + "extrudeTools", EntityType.BODY);

        opBoolean(context, id + "subtractGrill", {
            "tools" : tools,
            "targets" : targetBody,
            "operationType" : BooleanType.SUBTRACT
        });
    }

    // Clean up sketch body
    opDeleteBodies(context, id + "deleteSketch", {
        "entities" : qCreatedBy(id + "sketchGrill", EntityType.BODY)
    });
});
