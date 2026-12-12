namespace AOC2026
{
        //tried
        //-6283.5, -7737

        public class Day07B
        {
                const double EPSILON = 0.0000001;
                const string POSITION_X = "POSITION_X";
                const string POSITION_Y = "POSITION_Y";
                const string TARGET = "X";

                Dictionary<string, List<Expression>> lookup = new();

                private class Expression
                {
                        public Dictionary<string, double> coefficients = new();

                        public void Eliminate(string var, Expression other)
                        {
                                double factor = coefficients[var] / other.coefficients[var];

                                foreach (string key in other.coefficients.Keys)
                                {
                                        coefficients.TryAdd(key, 0);

                                        coefficients[key] -= other.coefficients[key] * factor;

                                        if (Math.Abs(coefficients[key]) < EPSILON) coefficients.Remove(key);
                                }
                        }

                        public Expression Copy()
                        {
                                Expression other = new();
                                foreach (string key in coefficients.Keys)
                                {
                                        other.coefficients[key] = coefficients[key];
                                }

                                return other;
                        }
                }


                public void Solve(List<string> data)
                {
                        foreach (string line in data)
                        {
                                string[] parts = line.Split(' ');

                                Expression expression = new();

                                if (parts[2] == "at")
                                {
                                        string var = parts[0];

                                        string[] positions = parts[3].Split(',');
                                        (int x, int y) position = (int.Parse(positions[0]), int.Parse(positions[1]));

                                        expression.coefficients[var] = 1;
                                        expression.coefficients[POSITION_X] = -position.x;
                                        expression.coefficients[POSITION_Y] = -position.y;

                                        lookup.TryAdd(var, new());
                                        lookup[var].Add(expression);
                                }
                                else if (parts[2] == "between")
                                {
                                        string var1 = parts[0];
                                        string var2 = parts[3];
                                        string var3 = parts[5];

                                        expression.coefficients[var1] = -1;
                                        expression.coefficients[var2] = 0.5;
                                        expression.coefficients[var3] = 0.5;

                                        lookup.TryAdd(var1, new());
                                        lookup[var1].Add(expression);
                                        lookup.TryAdd(var2, new());
                                        lookup[var2].Add(expression);
                                        lookup.TryAdd(var3, new());
                                        lookup[var3].Add(expression);
                                }
                                else
                                {
                                        string var1 = parts[0];
                                        string var2 = parts[4];

                                        string[] positions = parts[2].Split(',');
                                        (int x, int y) position = (int.Parse(positions[0]), int.Parse(positions[1]));

                                        expression.coefficients[var1] = 1;
                                        expression.coefficients[var2] = -1;
                                        expression.coefficients[POSITION_X] = -position.x;
                                        expression.coefficients[POSITION_Y] = -position.y;

                                        lookup.TryAdd(var1, new());
                                        lookup[var1].Add(expression);
                                        lookup.TryAdd(var2, new());
                                        lookup[var2].Add(expression);
                                }
                        }

                        HashSet<Expression> used = new();
                        Expression xEx = lookup["X"].ElementAt(0);
                        used.Add(xEx);
                        Expression answer = Compute(xEx, used);

                        double factor = (answer.coefficients[TARGET] * -1);

                        Console.WriteLine(answer.coefficients[POSITION_X] / factor + ", " + answer.coefficients[POSITION_Y] / factor);
                }

                private Expression Compute(Expression ex, HashSet<Expression> used)
                {
                        string elimVar = "";
                        foreach (string var in ex.coefficients.Keys)
                        {
                                if (var == TARGET || var == POSITION_X || var == POSITION_Y) continue;

                                elimVar = var;
                                break;
                        }

                        if (elimVar == "") return ex;

                        foreach (Expression otherEx in lookup[elimVar])
                        {
                                if (used.Contains(otherEx))
                                {
                                        continue;
                                }

                                Expression copy = ex.Copy();
                                copy.Eliminate(elimVar, otherEx);
                                used.Add(otherEx);

                                Expression result = Compute(copy, used);

                                used.Remove(otherEx);

                                if (result != null) return result;
                        }

                        return null;
                }

                public string PrintPosition((int x, int y) position)
                {
                        return "(" + position.x + ", " + position.y + ")";
                }
        }
}