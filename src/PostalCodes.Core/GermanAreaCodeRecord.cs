namespace PostalCodes.Core;

public sealed record GermanAreaCodeRecord(
    string AreaCode,
    string Name,
    bool IsActive,
    string SourceVersion);
