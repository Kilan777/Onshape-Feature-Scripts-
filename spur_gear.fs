FeatureScript 2411;
import(path : "onshape/std/geometry.fs", version : "2411.0");

annotation { "Feature Type Name" : "Spur Gear" }
export const spurGear = defineFeature(function(context is Context, id is Id, definition is map)
precondition
{
    annotation { "Name" : "Center Plane or Face", "Filter" : EntityType.FACE }
    definition.centerPlane is Query;

    annotation { "Name" : "Number of Teeth" }
    isInteger(definition.teeth, { (min) : 3, (default) : 18, (max) : 100 } as IntegerBounds);

    annotation { "Name" : "Module (mm)" }
    isLength(definition.module, { (min) : 0.1 * millimeter, (default) : 2.0 * millimeter, (max) : 50.0 * millimeter } as LengthBounds);

    annotation { "Name" : "Gear Thickness" }
    isLength(definition.thickness, { (min) : 0.5 * millimeter, (default) : 10.0 * millimeter, (max) : 200.0 * millimeter } as LengthBounds);
}
{
    var teeth = definition.teeth;
    var module = definition.module;
    var thickness = definition.thickness;

    // Calculate plane properties
    var plane = evFaceTangentPlane(context, { "face" : definition.centerPlane });

    // Gear calculations
    var pitchRadius = (module * teeth) / 2.0;
    var addendum = module;
    var dedendum = 1.25 * module;
    var outerRadius = pitchRadius + addendum;
    var rootRadius = pitchRadius - dedendum;

    // 1. Create the hub / root cylinder
    var sketchHub = newSketchOnPlane(context, id + "sketchHub", {
        "sketchPlane" : plane
    });
    skCircle(sketchHub, "circleHub", {
        "center" : vector(0, 0) * millimeter,
        "radius" : rootRadius
    });
    skSolve(sketchHub);

    opExtrude(context, id + "extrudeHub", {
        "entities" : qSketchRegion(id + "sketchHub", true),
        "direction" : plane.normal,
        "endBound" : BoundingType.BLIND,
        "endDepth" : thickness
    });

    // 2. Create a single tooth profile
    // Angular width of a single tooth at the pitch radius is PI/teeth radians (half the circular pitch angle)
    var thetaPitch = (PI / teeth);
    var thetaOuter = thetaPitch * 0.45; // Narrower at the outer tip
    var thetaRoot = thetaPitch * 1.25;  // Wider at the root for strength and fillet spacing

    // Symmetrical coordinates for the tooth profile
    var P_root_L = vector(rootRadius * sin(-thetaRoot / 2.0), rootRadius * cos(-thetaRoot / 2.0));
    var P_pitch_L = vector(pitchRadius * sin(-thetaPitch / 2.0), pitchRadius * cos(-thetaPitch / 2.0));
    var P_tip_L = vector(outerRadius * sin(-thetaOuter / 2.0), outerRadius * cos(-thetaOuter / 2.0));

    var P_tip_R = vector(outerRadius * sin(thetaOuter / 2.0), outerRadius * cos(thetaOuter / 2.0));
    var P_pitch_R = vector(pitchRadius * sin(thetaPitch / 2.0), pitchRadius * cos(thetaPitch / 2.0));
    var P_root_R = vector(rootRadius * sin(thetaRoot / 2.0), rootRadius * cos(thetaRoot / 2.0));

    var sketchTooth = newSketchOnPlane(context, id + "sketchTooth", {
        "sketchPlane" : plane
    });
    skLineSegment(sketchTooth, "lineL1", {
        "start" : P_root_L,
        "end" : P_pitch_L
    });
    skLineSegment(sketchTooth, "lineL2", {
        "start" : P_pitch_L,
        "end" : P_tip_L
    });
    skLineSegment(sketchTooth, "lineTip", {
        "start" : P_tip_L,
        "end" : P_tip_R
    });
    skLineSegment(sketchTooth, "lineR2", {
        "start" : P_tip_R,
        "end" : P_pitch_R
    });
    skLineSegment(sketchTooth, "lineR1", {
        "start" : P_pitch_R,
        "end" : P_root_R
    });
    skLineSegment(sketchTooth, "lineRoot", {
        "start" : P_root_R,
        "end" : P_root_L
    });
    skSolve(sketchTooth);

    opExtrude(context, id + "extrudeTooth", {
        "entities" : qSketchRegion(id + "sketchTooth", true),
        "direction" : plane.normal,
        "endBound" : BoundingType.BLIND,
        "endDepth" : thickness
    });

    // 3. Replicate tooth around the axis using opPattern
    var axis = line(plane.origin, plane.normal);
    for (var i = 1; i < teeth; i += 1)
    {
        var angle = (i * 360.0 / teeth) * degree;
        var transformName = "transformTooth" ~ i;
        opPattern(context, id + transformName, {
            "entities" : qCreatedBy(id + "extrudeTooth", EntityType.BODY),
            "transforms" : [rotationAround(axis, angle)]
        });
    }

    // 4. Merge all tooth bodies and the hub body together
    var allParts = qUnion([
        qCreatedBy(id + "extrudeHub", EntityType.BODY),
        qCreatedBy(id + "extrudeTooth", EntityType.BODY),
        qCreatedBy(id + "transformTooth*", EntityType.BODY)
    ]);

    opBoolean(context, id + "booleanUnion", {
        "tools" : allParts,
        "operationType" : BooleanType.UNION
    });

    // Delete the temporary sketches to keep the Workspace clean
    opDeleteBodies(context, id + "deleteSketches", {
        "entities" : qUnion([
            qCreatedBy(id + "sketchHub", EntityType.BODY),
            qCreatedBy(id + "sketchTooth", EntityType.BODY)
        ])
    });
});
