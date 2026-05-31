FeatureScript 2411;
import(path : "onshape/std/geometry.fs", version : "2411.0");

export enum MetricThreadSize
{
    M3,
    M4,
    M5,
    M6,
    M8,
    M10,
    M12,
    M16
}

annotation { "Feature Type Name" : "Hex Nut" }
export const hexNut = defineFeature(function(context is Context, id is Id, definition is map)
precondition
{
    annotation { "Name" : "Placement Plane", "Filter" : EntityType.FACE }
    definition.placementPlane is Query;

    annotation { "Name" : "Thread Size" }
    definition.threadSize is MetricThreadSize;

    annotation { "Name" : "Custom Nut Size" }
    definition.customNutSize is boolean;

    if (definition.customNutSize)
    {
        annotation { "Name" : "Width Across Flats (mm)" }
        isLength(definition.flatToFlat, { (min) : 1.0 * millimeter, (default) : 10.0 * millimeter, (max) : 200.0 * millimeter } as LengthBounds);

        annotation { "Name" : "Hole Diameter (mm)" }
        isLength(definition.holeDiameter, { (min) : 0.5 * millimeter, (default) : 5.0 * millimeter, (max) : 100.0 * millimeter } as LengthBounds);

        annotation { "Name" : "Nut Thickness" }
        isLength(definition.thickness, { (min) : 0.5 * millimeter, (default) : 5.0 * millimeter, (max) : 100.0 * millimeter } as LengthBounds);
    }
}
{
    // Define standard ISO metric data: { flatToFlat (mm), thickness (mm), holeDiameter (mm) }
    var metricData = {
        MetricThreadSize.M3  : { "flatToFlat" : 5.5,  "thickness" : 2.4,  "hole" : 2.5 },
        MetricThreadSize.M4  : { "flatToFlat" : 7.0,  "thickness" : 3.2,  "hole" : 3.3 },
        MetricThreadSize.M5  : { "flatToFlat" : 8.0,  "thickness" : 4.0,  "hole" : 4.2 },
        MetricThreadSize.M6  : { "flatToFlat" : 10.0, "thickness" : 5.0,  "hole" : 5.0 },
        MetricThreadSize.M8  : { "flatToFlat" : 13.0, "thickness" : 6.5,  "hole" : 6.8 },
        MetricThreadSize.M10 : { "flatToFlat" : 17.0, "thickness" : 8.0,  "hole" : 8.5 },
        MetricThreadSize.M12 : { "flatToFlat" : 19.0, "thickness" : 10.0, "hole" : 10.2 },
        MetricThreadSize.M16 : { "flatToFlat" : 24.0, "thickness" : 13.0, "hole" : 14.0 }
    };

    var flatToFlat;
    var holeDiameter;
    var thickness;

    if (definition.customNutSize)
    {
        flatToFlat = definition.flatToFlat;
        holeDiameter = definition.holeDiameter;
        thickness = definition.thickness;
    }
    else
    {
        var data = metricData[definition.threadSize];
        flatToFlat = data.flatToFlat * millimeter;
        thickness = data.thickness * millimeter;
        holeDiameter = data.hole * millimeter;
    }

    // Solve placement plane
    var plane = evFaceTangentPlane(context, { "face" : definition.placementPlane });

    // Sketching Hexagon coordinates
    // R is circumradius of hexagon: flatToFlat / cos(30 deg)
    var r = flatToFlat / sqrt(3.0);
    var vertices = [];
    for (var i = 0; i < 6; i += 1)
    {
        var angle = i * 60.0 * degree;
        vertices = append(vertices, vector(r * cos(angle), r * sin(angle)));
    }

    var sketch = newSketchOnPlane(context, id + "sketchNut", {
        "sketchPlane" : plane
    });

    // Draw the 6 external lines of the hex
    for (var i = 0; i < 6; i += 1)
    {
        skLineSegment(sketch, "hexLine" ~ i, {
            "start" : vertices[i],
            "end" : vertices[(i + 1) % 6]
        });
    }

    // Draw the internal circular cutout
    skCircle(sketch, "innerCircle", {
        "center" : vector(0, 0) * millimeter,
        "radius" : holeDiameter / 2.0
    });

    skSolve(sketch);

    // Extrude hex nut blank
    opExtrude(context, id + "extrudeNut", {
        "entities" : qSketchRegion(id + "sketchNut", true),
        "direction" : plane.normal,
        "endBound" : BoundingType.BLIND,
        "endDepth" : thickness
    });

    // Delete sketch body to clean up Part Studio tree
    opDeleteBodies(context, id + "deleteSketch", {
        "entities" : qCreatedBy(id + "sketchNut", EntityType.BODY)
    });
});
