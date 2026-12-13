namespace RiskManagement;

public interface IPositionRecord
{
    Guid PositionGuid { get; set; }
    long Revision { get; set; }
}

public interface IArchiveRecord { }
