
namespace LibrarySystem_core.Validations
{
    public class Validation
    {
        public int CheckIntInput(string input)
        {
            if (int.TryParse(input, out int result)) return result;
            else throw new FormatException("invalid input!!!");
        }
    }
}
