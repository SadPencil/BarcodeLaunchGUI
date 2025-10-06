namespace SerialAction.Services.SerialPortServices;
public static class SerialLineBreakHelper {
    public static string GetLineBreakString(SerialLineBreak lineBreak) => lineBreak switch {
        SerialLineBreak.LF => "\n",
        SerialLineBreak.CR => "\r",
        SerialLineBreak.CRLF => "\r\n",
        _ => throw new InvalidDataException("Invalid line break option."),
    };
}
