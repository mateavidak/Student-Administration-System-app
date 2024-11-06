using CLI.Console;
using CLI.DAO;


namespace CLI;

class Program
{
    static void Main()
    {
        StudentDAO students = new StudentDAO();
        ConsoleView view = new ConsoleView();
        view.RunMenu();

    }
}
