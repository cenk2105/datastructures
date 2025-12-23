using System;
using System.Collections.Generic;

class Program
{
    static int Precedence(char op)
    {
        if (op == '+' || op == '-') return 1;
        if (op == '*' || op == '/') return 2;
        return 0;
    }

    static string InfixToPostfix(string infix)
    {
        Stack<char> stack = new Stack<char>();
        string postfix = "";

        foreach (char ch in infix)
        {
            // Operand ise
            if (char.IsLetterOrDigit(ch))
            {
                postfix += ch;
            }
            // '(' ise
            else if (ch == '(')
            {
                stack.Push(ch);
            }
            // ')' ise
            else if (ch == ')')
            {
                while (stack.Count > 0 && stack.Peek() != '(')
                {
                    postfix += stack.Pop();
                }
                stack.Pop(); // '(' çıkar
            }
            // Operatör ise
            else
            {
                while (stack.Count > 0 &&
                       Precedence(stack.Peek()) >= Precedence(ch))
                {
                    postfix += stack.Pop();
                }
                stack.Push(ch);
            }
        }

        // Stack'te kalanları çıkar
        while (stack.Count > 0)
        {
            postfix += stack.Pop();
        }

        return postfix;
    }

    static void Main()
    {
        string exp1 = "a*b+c";
        string exp2 = "(a+b)*c";

        Console.WriteLine($"Infix: {exp1} → Postfix: {InfixToPostfix(exp1)}");
        Console.WriteLine($"Infix: {exp2} → Postfix: {InfixToPostfix(exp2)}");
    }
}