using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using System.Collections.Generic;
using System.Linq;

var botToken = ("var botToken = "YOUR_BOT_TOKEN_HERE";");
var botClient = new TelegramBotClient(botToken);

// Хранилище расписаний (в реальном проекте используйте БД)
var userSchedules = new Dictionary<long, List<(TimeSpan Time, string Subject)>>();

var receiverOptions = new ReceiverOptions
{
    AllowedUpdates = new UpdateType[] { UpdateType.Message }
};

using var cts = new CancellationTokenSource();

Console.WriteLine("Бот запускается...");

botClient.StartReceiving(
    updateHandler: HandleUpdateAsync,
    errorHandler: HandlePollingErrorAsync,
    receiverOptions: receiverOptions,
    cancellationToken: cts.Token);

var me = await botClient.GetMe();
Console.WriteLine($"✅ Бот работает: @{me.Username}");
Console.WriteLine("Нажми Enter, чтобы выключить");

Console.ReadLine();
cts.Cancel();
Console.WriteLine("Бот остановлен");

async Task HandleUpdateAsync(ITelegramBotClient botClient, Update update, CancellationToken cancellationToken)
{
    if (update.Message is not Message message || message.Text is not string messageText)
        return;

    var chatId = message.Chat.Id;
    var firstName = message.Chat.FirstName ?? "пользователь";
    var text = messageText.ToLower();

    Console.WriteLine($"Получено сообщение от {firstName}: {messageText}");

    string responseText;

    // Модуль формул
    if (text.StartsWith("формула "))
    {
        responseText = GetFormula(text.Replace("формула ", ""));
    }
    // Модуль расписания
    else if (text.StartsWith("расписание "))
    {
        responseText = SetSchedule(chatId, text.Replace("расписание ", ""));
    }
    else if (text == "напомнить расписание")
    {
        responseText = GetSchedule(chatId);
    }
    // Модуль калькулятора
    else if (text.StartsWith("калькулятор "))
    {
        responseText = Calculate(text.Replace("калькулятор ", ""));
    }
    // Базовый функционал
    else
    {
        responseText = text switch
        {
            "привет" => $"Привет, {firstName}! 👋",
            "как дела?" => "Всё отлично, работаю! 🤖",
            "help" => "Доступные команды:\n" +
                        "• формула [тема] — формулы по физике/химии/математике\n" +
                        "• расписание [время] [предмет] — установить расписание\n" +
                        "• напомнить расписание — показать расписание\n" +
                        "• калькулятор [выражение] — вычислить выражение",
            _ => $"Ты написал: {messageText}"
        };
    }

    await botClient.SendMessage(
        chatId: chatId,
        text: responseText,
        cancellationToken: cancellationToken);
}

Task HandlePollingErrorAsync(ITelegramBotClient botClient, Exception exception, CancellationToken cancellationToken)
{
    Console.WriteLine($"❌ Ошибка: {exception.Message}");
    return Task.CompletedTask;
}

// Модуль формул
string GetFormula(string topic)
{
    return topic switch
    {
        "скорость" => "Формула скорости: $v = \\frac{s}{t}$",
        "сила" => "Второй закон Ньютона: $F = m \\cdot a$",
        "энергия" => "Кинетическая энергия: $E_k = \\frac{m \\cdot v^{2}}{2}$",
        "квадрат суммы" => "Квадрат суммы: $(a + b)^{2} = a^{2} + 2ab + b^{2}$",
        "теорема пифагора" => "Теорема Пифагора: $a^{2} + b^{2} = c^{2}$",
        "кислота" => "Общая формула кислот: $H_nX$ (где X — кислотный остаток)",
        "вода" => "Химическая формула воды: $\text{H}_2\text{O}$",
        _ => "Формула не найдена. Попробуйте: скорость, сила, энергия, квадрат суммы, теорема пифагора, кислота, вода"
    };
}

// Модуль расписания
string SetSchedule(long chatId, string scheduleData)
{
    try
    {
        var parts = scheduleData.Split(' ', 2);
        var time = TimeSpan.Parse(parts[0]);
        var subject = parts[1];

        if (!userSchedules.ContainsKey(chatId))
            userSchedules[chatId] = new List<(TimeSpan, string)>();

        userSchedules[chatId].Add((time, subject));
        return $"✅ Расписание обновлено: {time:hh\\:mm} — {subject}";
    }
    catch
    {
        return "❌ Ошибка формата. Используйте: расписание ЧЧ:ММ предмет";
    }
}

string GetSchedule(long chatId)
{
    if (!userSchedules.TryGetValue(chatId, out var schedule) || !schedule.Any())
        return "📋 Расписание не найдено. Установите его командой: расписание ЧЧ:ММ предмет";

    var result = "🗓️ Ваше расписание:\n";
    foreach (var (time, subject) in schedule.OrderBy(x => x.Item1))
        result += $"{time:hh\\:mm} — {subject}\n";

    return result;
}

// Модуль калькулятора
string Calculate(string expression)
{
    try
    {
        // Простая реализация калькулятора (для реального проекта используйте Math.NET или аналоги)
        var result = new System.Data.DataTable()
            .Compute(expression.Replace(',', '.'), null);
        return $"🧮 Результат: {result}";
    }
    catch
    {
        return "❌ Ошибка вычисления. Проверьте выражение.";
    }
}
