FeatureScript 2411;
import(path : "onshape/std/geometry.fs", version : "2411.0");

// Helper function to rotate a 2D vector by an angle
function rotate2d(v is Vector, angle is Angle) returns Vector
{
    var c = cos(angle);
    var s = sin(angle);
    return vector(v[0] * c - v[1] * s, v[0] * s + v[1] * c);
}

annotation { "Feature Type Name" : "Vent Slots" }
export const ventSlots = defineFeature(function(context is Context, id is Id, definition is map)
precondition
{
    annotation { "Name" : "Target Planar Face", "Filter" : EntityType.FACE }
    definition.targetFace is Query;

    annotation { "Name" : "Slot Width" }
    isLength(definition.slotWidth, { (min) : 0.5 * millimeter, (default) : 4.0 * millimeter, (max) : 50.0 * millimeter } as LengthBounds);

    annotation { "Name" : "Slot Length" }
    isLength(definition.slotLength, { (min) : 1.0 * millimeter, (default) : 25.0 * millimeter, (max) : 500.0 * millimeter } as LengthBounds);

    annotation { "Name" : "Slot Spacing" }
    isLength(definition.slotSpacing, { (min) : 1.0 * millimeter, (default) : 8.0 * millimeter, (max) : 100.0 * millimeter } as LengthBounds);

    annotation { "Name" : "Slot Count" }
    isInteger(definition.slotCount, { (min) : 1, (default) : 5, (max) : 100 } as IntegerBounds);

    annotation { "Name" : "Rotation Angle" }
    isAngle(definition.angle, { (min) : -360.0 * degree, (default) : 0.0 * degree, (max) : 360.0 * degree } as AngleBounds);
}
{
    var slotWidth = definition.slotWidth;
    var slotLength = definition.slotLength;
    var slotSpacing = definition.slotSpacing;
    var slotCount = definition.slotCount;
    var angle = definition.angle;

    // 1. Get face plane and bounding box
    var facePlane = evFaceTangentPlane(context, {
        "face" : definition.targetFace
    });

    var csys = coordSystem(facePlane.origin, facePlane.x, facePlane.normal);
    var bbox = evBox3d(context, {
        "topology" : definition.targetFace,
        "tight" : true,
        "cSys" : csys
    });

    var xMin = bbox.minCorner[0];
    var xMax = bbox.maxCorner[0];
    var yMin = bbox.minCorner[1];
    var yMax = bbox.maxCorner[1];

    // Compute center of the bounding box
    var cxFace = (xMin + xMax) / 2.0;
    var cyFace = (yMin + yMax) / 2.0;

    // 2. Set up sketch
    var sketch = newSketchOnPlane(context, id + "sketchVents", {
        "sketchPlane" : facePlane
    });

    var h = (slotLength - slotWidth) / 2.0;
    if (h < 0.0 * millimeter)
    {
        h = 0.0 * millimeter;
    }
    var r = slotWidth / 2.0;

    // 3. Draw each slot in the array
    for (var i = 0; i < slotCount; i += 1)
    {
        var offset = (i - (slotCount - 1) / 2.0) * slotSpacing;
        
        // Slot center position in local coordinates (array runs perpendicular to slot length direction)
        var arrayAngle = angle + 90.0 * degree;
        var cx = cxFace + offset * cos(arrayAngle);
        var cy = cyFace + offset * sin(arrayAngle);
        var slotCenter = vector(cx, cy);

        // Define slot profile points in unrotated local slot coordinates
        var localStartL = vector(-r, -h);
        var localEndL = vector(-r, h);
        var localStartR = vector(r, -h);
        var localEndR = vector(r, h);
        
        var localMidTop = vector(0.0 * millimeter, h + r);
        var localMidBottom = vector(0.0 * millimeter, -h - r);

        // Rotate and translate points to actual sketch coordinates
        var pStartL = slotCenter + rotate2d(localStartL, angle);
        var pEndL = slotCenter + rotate2d(localEndL, angle);
        var pStartR = slotCenter + rotate2d(localStartR, angle);
        var pEndR = slotCenter + rotate2d(localEndR, angle);
        
        var pMidTop = slotCenter + rotate2d(localMidTop, angle);
        var pMidBottom = slotCenter + rotate2d(localMidBottom, angle);

        var slotId = "slot_" ~ i;

        // Draw left side straight line
        skLineSegment(sketch, slotId ~ "_lineL", {
            "start" : pStartL,
            "end" : pEndL
        });

        // Draw top semicircular arc
        skArc(sketch, slotId ~ "_arcTop", {
            "start" : pEndL,
            "mid" : pMidTop,
            "end" : pEndR
        });

        // Draw right side straight line
        skLineSegment(sketch, slotId ~ "_lineR", {
            "start" : pEndR,
            "end" : pStartR
        });

        // Draw bottom semicircular arc
        skArc(sketch, slotId ~ "_arcBottom", {
            "start" : pStartR,
            "mid" : pMidBottom,
            "end" : pStartL
        });
    }

    skSolve(sketch);

    // 4. Extrude slot profiles as tool bodies
    opExtrude(context, id + "extrudeTools", {
        "entities" : qSketchRegion(id + "sketchVents", true),
        "direction" : -facePlane.normal,
        "endBound" : BoundingType.THROUGH_ALL
    });

    // 5. Subtract tools from target body
    var targetBody = qOwnerBody(definition.targetFace);
    var tools = qCreatedBy(id + "extrudeTools", EntityType.BODY);

    opBoolean(context, id + "subtractVents", {
        "tools" : tools,
        "targets" : targetBody,
        "operationType" : BooleanType.SUBTRACT
    });

    // Clean up temporary sketch body
    opDeleteBodies(context, id + "deleteSketch", {
        "entities" : qCreatedBy(id + "sketchVents", EntityType.BODY)
    });
});
