namespace Dayline.Api.Models.Enums;

/// <summary>Bristol Stool Chart. Stored as its number (1–7).</summary>
public enum BristolStoolType
{
    /// <summary>Separate hard lumps, like nuts (severe constipation).</summary>
    SeparateHardLumps = 1,
    /// <summary>Lumpy, sausage-shaped (mild constipation).</summary>
    LumpySausage = 2,
    /// <summary>Sausage with cracks on the surface (normal).</summary>
    CrackedSausage = 3,
    /// <summary>Smooth, soft sausage or snake (normal / ideal).</summary>
    SmoothSausage = 4,
    /// <summary>Soft blobs with clear-cut edges (lacking fibre).</summary>
    SoftBlobs = 5,
    /// <summary>Fluffy, mushy pieces with ragged edges (mild diarrhoea).</summary>
    MushyPieces = 6,
    /// <summary>Watery, no solid pieces (severe diarrhoea).</summary>
    Watery = 7
}
