public class Interpreter
{
    Dictionary<string, int> intVar = new Dictionary<string, int>();
    Dictionary<string, float> floatVar = new Dictionary<string, float>();
    Dictionary<string, double> doubleVar = new Dictionary<string, double>();
    Dictionary<string, string> stringVar = new Dictionary<string, string>();

    public void run(string[] lines)
    {
        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i].Trim();

            if (string.IsNullOrWhiteSpace(line))
                continue;

            string[] parts = line.Split(' ');

            string command = parts[0];

            switch (command)
            {
                case "PRINT":

                    Print(parts);
                    break;

                case "SET":

                    SetVariable(parts);
                    break;

                case "INPUT":

                    Input(parts);
                    break;

                case "IF":

                    i = HandleIf(lines, i);
                    break;

                case "ELSE":

                    i = HandleElse(lines, i);
                    break;

                case "ENDIF":
                    break;

                case "WHILE":

                    i = HandleWhile(lines, i);
                    break;

                case "ENDWHILE":
                    i = GoBackToWhile(lines, i);
                    break;

                case "INCREASE":
                    Increase(parts);
                    break;

                case "ADD":

                    Add(parts);
                    break;

                case "SUB":

                    Sub(parts);
                    break;

                case "MUL":

                    Mul(parts);
                    break;

                case "DIV":

                    Div(parts);
                    break;

                default:

                    Console.WriteLine("Invalid Command!");
                    break;
            }
        }
    }

    public void Print(string[] parts)
    {
        for (int i = 1; i < parts.Length; i++)
        {
            if (parts[i].Equals("-"))
            {
                int j;
                for (j = i + 1; j < parts.Length && !parts[j].Equals("-"); j++)
                {
                    Console.Write(parts[j] + " ");
                }
                i = j;
            }
            else if (parts[i].Equals("NEWLINE"))
            {
                Console.WriteLine();
            }
            else
            {
                int varType = isVariableExist(parts[i]);

                switch (varType)
                {
                    case 1:

                        Console.Write(intVar[parts[i]]);
                        break;

                    case 2:

                        Console.Write(floatVar[parts[i]]);
                        break;

                    case 3:

                        Console.Write(doubleVar[parts[i]]);
                        break;

                    case 4:

                        Console.Write(stringVar[parts[i]]);
                        break;

                    default:

                        Console.WriteLine("Variable: " + parts[i] + " does not exist");
                        break;
                }
            }
        }
    }

    public void SetVariable(string[] parts)
    {
        int len = parts.Length;

        if (len == 3)
        {
            if (parts[2] == "INT")
            {
                intVar[parts[1]] = 0;
            }
            else if (parts[2] == "FLOAT")
            {
                floatVar[parts[1]] = 0.0f;
            }
            else if (parts[2] == "DOUBLE")
            {
                doubleVar[parts[1]] = 0.0;
            }
            else if (parts[2] == "STRING")
            {
                stringVar[parts[1]] = "";
            }
            else
            {
                Console.WriteLine("Invalid Variable Data Type");
            }
        }
        else if (len == 4)
        {
            if (parts[3] == "INT")
            {
                intVar[parts[1]] = int.Parse(parts[2]);
            }
            else if (parts[3] == "FLOAT")
            {
                floatVar[parts[1]] = float.Parse(parts[2]);
            }
            else if (parts[3] == "DOUBLE")
            {
                doubleVar[parts[1]] = double.Parse(parts[2]);
            }
            else if (parts[3] == "STRING")
            {
                stringVar[parts[1]] = parts[2];
            }
            else
            {
                Console.WriteLine("Invalid Variable Data Type");
            }
        }
        else
        {
            Console.WriteLine("Syntax Error");
        }
    }

    public void Input(string[] parts)
    {
        int len = parts.Length;

        if (len < 2)
        {
            Console.WriteLine("Syntax Error");
            return;
        }
        else if (len == 2)
        {
            Console.Write(" ");
        }
        else
        {
            for (int i = 2; i < len; i++)
            {
                Console.Write(parts[i] + " ");
            }
        }
        int varType = isVariableExist(parts[1]);
        switch (varType)
        {
            case 1:

                intVar[parts[1]] = Convert.ToInt32(Console.ReadLine());
                break;

            case 2:

                floatVar[parts[1]] = Convert.ToSingle(Console.ReadLine());
                break;

            case 3:

                doubleVar[parts[1]] = Convert.ToDouble(Console.ReadLine());
                break;

            case 4:

                stringVar[parts[1]] = Console.ReadLine() ?? "";
                break;
        }
    }

    public int HandleIf(string[] lines, int index)
    {
        string line = lines[index].Trim();
        if (string.IsNullOrWhiteSpace(line))
            return index;
        string[] parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        bool condition = true;
        bool condition1 = false;
        bool condition2 = false;

        if (!intVar.ContainsKey(parts[1]))
        {
            Console.WriteLine("Variable " + parts[1] + " not Declared");
            return index;
        }

        int val1 = intVar[parts[1]];
        int cmp1 = Convert.ToInt32(parts[3]);

        switch (parts[2])
        {
            case "=":

                condition1 = val1 == cmp1;
                break;

            case "!=":

                condition1 = val1 != cmp1;
                break;

            case ">":

                condition1 = val1 > cmp1;
                break;

            case "<":

                condition1 = val1 < cmp1;
                break;

            case ">=":

                condition1 = val1 >= cmp1;
                break;

            case "<=":

                condition1 = val1 <= cmp1;
                break;

            default:

                Console.WriteLine("Invalid Operator");
                break;
        }

        if (parts.Length > 4)
        {
            if (!intVar.ContainsKey(parts[5]))
            {
                Console.WriteLine("Variable " + parts[5] + " not Declared");
                return index;
            }

            int val2 = intVar[parts[5]];
            int cmp2 = Convert.ToInt32(parts[7]);

            switch (parts[6])
            {
                case "=":

                    condition2 = val2 == cmp2;
                    break;

                case "!=":

                    condition2 = val2 != cmp2;
                    break;

                case ">":

                    condition2 = val2 > cmp2;
                    break;

                case "<":

                    condition2 = val2 < cmp2;
                    break;

                case ">=":

                    condition2 = val2 >= cmp2;
                    break;

                case "<=":

                    condition2 = val2 <= cmp2;
                    break;

                default:

                    Console.WriteLine("Invalid Operator");
                    break;
            }

            if (parts[4] == "AND")
            {
                condition = condition1 && condition2;
            }
            else if (parts[4] == "OR")
            {
                condition = condition1 || condition2;
            }
            else
            {
                Console.WriteLine("Invalid Logical Operator");
            }
        }
        else
        {
            condition = condition1;
        }

        if (condition)
        {
            return index;
        }
        else
        {
            for (int i = index + 1; i < lines.Length; i++)
            {
                string l = lines[i].Trim();
                if (l.StartsWith("ELSE"))
                {
                    return i;
                }
                if (l.StartsWith("ENDIF"))
                {
                    return i;
                }
            }
        }

        return index;
    }

    public int HandleElse(string[] lines, int index)
    {
        for (int i = index + 1; i < lines.Length; i++)
        {
            string line = lines[i].Trim();
            if (line.StartsWith("ENDIF"))
            {
                return i;
            }
        }
        return index;
    }

    public int HandleWhile(string[] lines, int index)
    {
        string line = lines[index].Trim();
        if (string.IsNullOrWhiteSpace(line))
            return index;
        string[] parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (!intVar.ContainsKey(parts[1]))
        {
            Console.WriteLine("Variable not declared: " + parts[1]);
            return index;
        }

        int val = intVar[parts[1]];
        int cmp = Convert.ToInt32(parts[3]);

        bool condition = false;

        switch (parts[2])
        {
            case "<":
                condition = val < cmp;
                break;
            case ">":
                condition = val > cmp;
                break;
            case "=":
                condition = val == cmp;
                break;
            case "!=":
                condition = val != cmp;
                break;
            case "<=":
                condition = val <= cmp;
                break;
            case ">=":
                condition = val >= cmp;
                break;
            default:
                Console.WriteLine("Invalid operator in WHILE");
                break;
        }

        if (!condition)
        {
            for (int i = index + 1; i < lines.Length; i++)
            {
                if (lines[i].Trim().StartsWith("ENDWHILE"))
                {
                    return i;
                }
            }
        }
        return index;
    }

    public int GoBackToWhile(string[] lines, int index)
    {
        for (int i = index - 1; i >= 0; i--)
        {
            if (lines[i].Trim().StartsWith("WHILE"))
            {
                return i - 1;
            }
        }

        return index;
    }

    public void Increase(string[] parts)
    {
        if (parts.Length != 4 || parts[2] != "BY")
        {
            Console.WriteLine("Invalid INCREASE syntax");
            return;
        }

        string varName = parts[1];
        int value = Convert.ToInt32(parts[3]);

        if (!intVar.ContainsKey(varName))
        {
            Console.WriteLine("Variable not declared: " + varName);
            return;
        }

        intVar[varName] += value;
    }

    public void Add(string[] parts)
    {
        int len = parts.Length;
        int varType = isVariableExist(parts[len - 1]);
        switch (varType)
        {
            case 1:

                int res1 = 0;
                bool success1 = true;
                for (int i = 1; !parts[i].Equals("INTO"); i++)
                {
                    int partType = isVariableExist(parts[i]);
                    if (partType == 1)
                        res1 += intVar[parts[i]];
                    else
                    {
                        Console.WriteLine("All Variable Must Be Same Data Type");
                        success1 = false;
                        break;
                    }
                }
                if (success1)
                {
                    intVar[parts[len - 1]] = res1;
                }
                break;

            case 2:

                float res2 = 0;
                bool success2 = true;
                for (int i = 1; !parts[i].Equals("INTO"); i++)
                {
                    int partType = isVariableExist(parts[i]);
                    if (partType == 2)
                        res2 += floatVar[parts[i]];
                    else
                    {
                        Console.WriteLine("All Variable Must Be Same Data Type");
                        success2 = false;
                        break;
                    }
                }
                if (success2)
                {
                    floatVar[parts[len - 1]] = res2;
                }
                break;

            case 3:

                double res3 = 0;
                bool success3 = true;
                for (int i = 1; !parts[i].Equals("INTO"); i++)
                {
                    int partType = isVariableExist(parts[i]);
                    if (partType == 3)
                        res3 += doubleVar[parts[i]];
                    else
                    {
                        Console.WriteLine("All Variable Must Be Same Data Type");
                        success3 = false;
                        break;
                    }
                }
                if (success3)
                {
                    doubleVar[parts[len - 1]] = res3;
                }
                break;

            default:

                Console.WriteLine("Invalid Variable Data Type");
                break;
        }
    }

    public void Sub(string[] parts)
    {
        int len = parts.Length;
        int varType = isVariableExist(parts[len - 1]);
        switch (varType)
        {
            case 1:

                int res1 = 0;
                bool success1 = true;
                for (int i = 1; !parts[i].Equals("INTO"); i++)
                {
                    int partType = isVariableExist(parts[i]);
                    if (partType == 1)
                        if (i == 1)
                            res1 = intVar[parts[i]];
                        else
                            res1 -= intVar[parts[i]];
                    else
                    {
                        Console.WriteLine("All Variable Must Be Same Data Type");
                        success1 = false;
                        break;
                    }
                }
                if (success1)
                {
                    intVar[parts[len - 1]] = res1;
                }
                break;

            case 2:

                float res2 = 0;
                bool success2 = true;
                for (int i = 1; !parts[i].Equals("INTO"); i++)
                {
                    int partType = isVariableExist(parts[i]);
                    if (partType == 2)
                        if (i == 1)
                            res2 = floatVar[parts[i]];
                        else
                            res2 -= floatVar[parts[i]];
                    else
                    {
                        Console.WriteLine("All Variable Must Be Same Data Type");
                        success2 = false;
                        break;
                    }
                }
                if (success2)
                {
                    floatVar[parts[len - 1]] = res2;
                }
                break;

            case 3:

                double res3 = 0;
                bool success3 = true;
                for (int i = 1; !parts[i].Equals("INTO"); i++)
                {
                    int partType = isVariableExist(parts[i]);
                    if (partType == 3)
                        if (i == 1)
                            res3 = doubleVar[parts[i]];
                        else
                            res3 -= doubleVar[parts[i]];
                    else
                    {
                        Console.WriteLine("All Variable Must Be Same Data Type");
                        success3 = false;
                        break;
                    }
                }
                if (success3)
                {
                    doubleVar[parts[len - 1]] = res3;
                }
                break;

            default:

                Console.WriteLine("Invalid Variable Data Type");
                break;
        }
    }

    public void Mul(string[] parts)
    {
        int len = parts.Length;
        int varType = isVariableExist(parts[len - 1]);
        switch (varType)
        {
            case 1:

                int res1 = 1;
                bool success1 = true;
                for (int i = 1; !parts[i].Equals("INTO"); i++)
                {
                    int partType = isVariableExist(parts[i]);
                    if (partType == 1)
                        res1 *= intVar[parts[i]];
                    else
                    {
                        Console.WriteLine("All Variable Must Be Same Data Type");
                        success1 = false;
                        break;
                    }
                }
                if (success1)
                {
                    intVar[parts[len - 1]] = res1;
                }
                break;

            case 2:

                float res2 = 1.0f;
                bool success2 = true;
                for (int i = 1; !parts[i].Equals("INTO"); i++)
                {
                    int partType = isVariableExist(parts[i]);
                    if (partType == 2)
                        res2 *= floatVar[parts[i]];
                    else
                    {
                        Console.WriteLine("All Variable Must Be Same Data Type");
                        success2 = false;
                        break;
                    }
                }
                if (success2)
                {
                    floatVar[parts[len - 1]] = res2;
                }
                break;

            case 3:

                double res3 = 1.0;
                bool success3 = true;
                for (int i = 1; !parts[i].Equals("INTO"); i++)
                {
                    int partType = isVariableExist(parts[i]);
                    if (partType == 3)
                        res3 *= doubleVar[parts[i]];
                    else
                    {
                        Console.WriteLine("All Variable Must Be Same Data Type");
                        success3 = false;
                        break;
                    }
                }
                if (success3)
                {
                    doubleVar[parts[len - 1]] = res3;
                }
                break;

            default:

                Console.WriteLine("Invalid Variable Data Type");
                break;
        }
    }

    public void Div(string[] parts)
    {
        int len = parts.Length;
        int varType = isVariableExist(parts[len - 1]);
        switch (varType)
        {
            case 1:

                int res1 = 0;
                bool success1 = true;
                for (int i = 1; !parts[i].Equals("INTO"); i++)
                {
                    int partType = isVariableExist(parts[i]);
                    if (partType == 1)
                        if (i == 1)
                        {
                            res1 = intVar[parts[i]];
                        }
                        else
                        {
                            res1 /= intVar[parts[i]];
                        }
                    else
                    {
                        Console.WriteLine("All Variable Must Be Same Data Type");
                        success1 = false;
                        break;
                    }
                }
                if (success1)
                {
                    intVar[parts[len - 1]] = res1;
                }
                break;

            case 2:

                float res2 = 0.0f;
                bool success2 = true;
                for (int i = 1; !parts[i].Equals("INTO"); i++)
                {
                    int partType = isVariableExist(parts[i]);
                    if (partType == 2)
                        if (i == 1)
                        {
                            res2 = floatVar[parts[i]];
                        }
                        else
                        {
                            res2 /= floatVar[parts[i]];
                        }
                    else
                    {
                        Console.WriteLine("All Variable Must Be Same Data Type");
                        success2 = false;
                        break;
                    }
                }
                if (success2)
                {
                    floatVar[parts[len - 1]] = res2;
                }
                break;

            case 3:

                double res3 = 0.0;
                bool success3 = true;
                for (int i = 1; !parts[i].Equals("INTO"); i++)
                {
                    int partType = isVariableExist(parts[i]);
                    if (partType == 3)
                        if (i == 1)
                        {
                            res3 = doubleVar[parts[i]];
                        }
                        else
                        {
                            res3 /= doubleVar[parts[i]];
                        }
                    else
                    {
                        Console.WriteLine("All Variable Must Be Same Data Type");
                        success3 = false;
                        break;
                    }
                }
                if (success3)
                {
                    doubleVar[parts[len - 1]] = res3;
                }
                break;

            default:

                Console.WriteLine("Invalid Variable Data Type");
                break;
        }
    }

    public int isVariableExist(string name)
    {
        if (intVar.ContainsKey(name))
        {
            return 1; // Returns int
        }
        else if (floatVar.ContainsKey(name))
        {
            return 2; // Returns float
        }
        else if (doubleVar.ContainsKey(name))
        {
            return 3; // Returns double
        }
        else if (stringVar.ContainsKey(name))
        {
            return 4; // Returns string
        }
        else
        {
            return 0; // Returns Variable Doesnt Exist
        }
    }
}
