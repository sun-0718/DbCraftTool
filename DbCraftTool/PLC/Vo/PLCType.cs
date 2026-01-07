using S7.Net; 

namespace DbCraftTool.PLC.Vo
{
    public enum PLCType
    {
        S7200 = CpuType.S7200,
        Logo0BA8 = CpuType.Logo0BA8,
        S7200Smart = CpuType.S7200Smart,
        S7300 = CpuType.S7300,
        S7400 = CpuType.S7400,
        S71200 = CpuType.S71200,
        S71500 = CpuType.S71500,
        ModbusTcp = 1001,
        Melsec = 1002,
        Omron = 1003,
    }
}
