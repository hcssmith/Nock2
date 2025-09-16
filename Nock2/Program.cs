namespace Nock2;

internal static class Program
{
    private static void Main(string[] args)
    {
        NockInterpreter.Nock("[12 [2 3]]");
    }
}

public static class NockInterpreter
{
    public static Noun Nock(string nockString)
    {
        Noun n = parseNockstring(nockString);

        return n;
    }

    private static Noun parseNockstring(string nockString)
    {
        
        List<NockToken> tokens = new List<NockToken>();
        for (int i = 0; i < nockString.Length; i++)
        {
            char c = nockString[i];
            switch (c)
            {
                case '[':
                    tokens.Add(new NockToken(NockToken.NockTokenType.CellOpen));
                    break;
                case ']':
                    tokens.Add(new NockToken(NockToken.NockTokenType.CellClose));
                    break;
                case char ch when Char.IsWhiteSpace(ch):
                    int next = i + 1;
                    if (next >= nockString.Length || !Char.IsWhiteSpace(nockString[next]))
                    {
                        tokens.Add(new NockToken(NockToken.NockTokenType.Separator));
                    }
                    else
                    {
                        for (int j = next; j < nockString.Length; j++)
                        {
                            if (!Char.IsWhiteSpace(nockString[j]))
                            {
                                i = j;
                                tokens.Add(new NockToken(NockToken.NockTokenType.Separator));
                            }
                        }
                    }
                    break;
                case char ch when Char.IsNumber(ch):
                    int v = Int32.Parse(ch.ToString());
                    tokens.Add(new NockToken(v));
                    break;
            }
        }

        foreach (NockToken nockToken in tokens)
        {
           Console.WriteLine(nockToken);
        }
        Noun n = 0;
        return n;
    }

    internal class NockToken
    {
        public NockTokenType Type;
        public int Value;
        
        public NockToken(NockTokenType type)
        {
            Type = type;
            Value = -1;
        }
        public NockToken(int value)
        {
            Type = NockTokenType.Number;
            Value = value;
        }

        public override string ToString() => $"{Type}:{Value}";
        

        internal enum NockTokenType
        {
            CellOpen,
            CellClose,
            Separator,
            Number
        }
    }
}