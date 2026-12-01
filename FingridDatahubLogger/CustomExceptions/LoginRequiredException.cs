namespace FingridDatahubLogger.CustomExceptions;

public class LoginRequiredException(string message) : Exception(message);
