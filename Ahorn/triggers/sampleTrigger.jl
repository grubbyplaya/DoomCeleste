module DoomCelesteSampleTrigger

using ..Ahorn, Maple

@mapdef Trigger "DoomCeleste/SampleTrigger" SampleTrigger(
    x::Integer, y::Integer, width::Integer=Maple.defaultTriggerWidth, height::Integer=Maple.defaultTriggerHeight,
    sampleProperty::Integer=0
)

const placements = Ahorn.PlacementDict(
    "Sample Trigger (DoomCeleste)" => Ahorn.EntityPlacement(
        SampleTrigger,
        "rectangle",
    )
)

end