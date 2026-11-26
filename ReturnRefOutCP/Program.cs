namespace ReturnRefOutCP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            First();
            Second();
        }

        static void First()
        {
            Console.WriteLine("Введите 4 ингредиента через строчку");
            string i1 = Console.ReadLine();
            string i2 = Console.ReadLine();
            string i3 = Console.ReadLine();
            string i4 = Console.ReadLine();

            CheckIngredients(i1, i2, i3, i4, out string burgerName);

            Console.WriteLine($"Результат: {burgerName}");
        }

        static void CheckIngredients(string ing1, string ing2, string ing3, string ing4, out string result)
        {
            string[] inputIngredients = {
                ing1.ToLower().Trim(),
                ing2.ToLower().Trim(),
                ing3.ToLower().Trim(),
                ing4.ToLower().Trim() 
            };

            string[] cheeseBurgerRecipe = { "сыр", "кетчуп", "котлета", "огурец" };

            string[] bigMacRecipe = { "специальный соус", "булочка с кунжутом", "две котлеты" };

            if (IsFullMatch(inputIngredients, cheeseBurgerRecipe))
            {
                result = "чизбургер";
            }
            else if (IsFullMatch(inputIngredients, bigMacRecipe))
            {
                result = "биг мак";
            }
            else
            {
                result = "Неведомая хрень";
            }
        }

        static bool IsFullMatch(string[] inputs, string[] recipe)
        {
            int matchedCount = 0;

            for (int i = 0; i < recipe.Length; i++)
            {
                for (int j = 0; j < inputs.Length; j++)
                {
                    if (recipe[i] == inputs[j])
                    {
                        matchedCount++;
                        break;
                    }
                }
            }
            return matchedCount == recipe.Length;
        }

        static void Second()
        {

        }
    }
}
