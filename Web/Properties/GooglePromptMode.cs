namespace Web.Properties;

/// <summary>
/// Режим параметра prompt для Google OAuth.
/// </summary>
public enum GooglePromptMode 
{
    Auto,           // Стандартное поведение Google (последний аккаунт)
    SelectAccount,  // Всегда показывать экран выбора аккаунта
    Consent,        // Всегда показывать экран согласий
    Login,          // Требовать повторный ввод пароля
    None            // Тихий режим (ошибка, если не авторизован)
}
