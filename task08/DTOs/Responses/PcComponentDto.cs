namespace task08.DTOs.Responses;

public class PcComponentDto
{
    public int Amount { get; set; }
    public ComponentDetailDto Component { get; set; } = null!;
}
