/*
нужно разобраться со следующими структурами:

Структура           Назначение

DOS Header          Заголовок MZ
DOS Stub            DOS-заглушка
PE Signature        Сигнатура PE
COFF Header         Информация о файле
Optional Header     PE32+ заголовок
Section Headers     Описание секций
.text               Машинный код
.rdata              Константы и данные
.idata              Таблица импорта
.data               Изменяемые данные

Для первого рабочего PE я бы сделал минимальную программу,
 которая просто завершает работу с кодом возврата 0.
После этого добавил бы вывод в консоль.

Для консольного ввода-вывода можно импортировать функции Windows API:

    GetStdHandle
    ReadFile
    WriteFile
    ExitProcess

Очень важно изучить Windows x64 Calling Convention:

    Первые четыре аргумента передаются через RCX, RDX, R8, R9.
    Вызывающая сторона резервирует 32 байта shadow space.
    Стек должен быть выровнен на 16 байт перед вызовом функции.
    Некоторые регистры являются non-volatile и должны сохраняться вызываемой функцией.

Ошибки в соглашении о вызовах могут приводить к трудноуловимым падениям программы.
*/

using NBfCompiler.Loggers;

namespace NBfCompiler.PE;

public sealed class PEWriter
{
    public void Write(string outputFileName, byte[] machineCode)
    {
        using var _ = Logger.Measure();
        // todo
    }
}