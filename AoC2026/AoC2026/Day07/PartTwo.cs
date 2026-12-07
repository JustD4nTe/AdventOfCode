using AoC.Shared;
using Microsoft.Z3;

namespace AoC2026.Day07;

public class PartTwo(string input) : Solution(input)
{
    private readonly Dictionary<string, RealExpr> _equations = [];

    public override long Solve()
    {
        var rawInput = File.ReadAllLines(Input);

        using var ctx = new Context();
        using var opt = ctx.MkOptimize();

        RealExpr exp_X, exp_Y;
        foreach (var line in rawInput)
        {
            var buff = line.Split(' ');

            (exp_X, exp_Y) = GetExpressions(ctx, buff[0]);

            if (buff[2] == "at")
            {
                buff = buff[^1].Split(',');

                opt.Add(ctx.MkEq(exp_X, ctx.MkReal(buff[0])));
                opt.Add(ctx.MkEq(exp_Y, ctx.MkReal(buff[1])));
            }
            else if (buff[2] == "between")
            {
                (var expA_X, var expA_Y) = GetExpressions(ctx, buff[3]);
                (var expB_X, var expB_Y) = GetExpressions(ctx, buff[5]);

                opt.Add(ctx.MkEq(ctx.MkMul(exp_X, ctx.MkReal("2")), ctx.MkAdd(expA_X, expB_X)));
                opt.Add(ctx.MkEq(ctx.MkMul(exp_Y, ctx.MkReal("2")), ctx.MkAdd(expA_Y, expB_Y)));
            }
            else
            {
                (var baseExp_X, var baseExp_Y) = GetExpressions(ctx, buff[4]);

                buff = buff[2].Split(',');

                opt.Add(ctx.MkEq(exp_X, ctx.MkAdd(baseExp_X, ctx.MkReal(buff[0]))));
                opt.Add(ctx.MkEq(exp_Y, ctx.MkAdd(baseExp_Y, ctx.MkReal(buff[1]))));
            }
        }


        var status = opt.Check();
        if (status != Status.SATISFIABLE)
        {
            throw new Exception($"Z3 could not find solution [status: {status}].");
        }

        var X = string.Join(", ", _equations.Where(x => x.Key.StartsWith("X_")).Select(x => opt.Model.Evaluate(x.Value)));
        
        Console.WriteLine($"({X})");

        return -1;
    }

    private (RealExpr, RealExpr) GetExpressions(Context ctx, string name) 
        => (GetExpression(ctx, $"{name}_X"), GetExpression(ctx, $"{name}_Y"));

    private RealExpr GetExpression(Context ctx, string name)
    {
        if (!_equations.TryGetValue(name, out var exp_X))
        {
            exp_X = ctx.MkRealConst(name);
            _equations[name] = exp_X;
        }

        return exp_X;
    }
}