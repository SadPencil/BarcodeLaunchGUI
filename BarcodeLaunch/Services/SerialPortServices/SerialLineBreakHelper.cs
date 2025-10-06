namespace BarcodeLaunch.Services.SerialPortServices;
public static class SerialLineBreakHelper {
    public static string GetLineBreakString(SerialLineBreak lineBreak) => lineBreak switch {
        SerialLineBreak.LF => "\n",
        SerialLineBreak.CR => "\r",
        SerialLineBreak.CRLF => "\r\n",
        // Cs_Txt_InvalidLineBreakOption: Invalid line break option.
        _ => throw new InvalidDataException(LocalizationResources.TextResources.Cs_Txt_InvalidLineBreakOption),
    };
}
