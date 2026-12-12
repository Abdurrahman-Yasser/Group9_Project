using System.Text;

namespace Group9_Project
{
    // Abdurrahman's Work
    public static class Utilities
    {
        public static List<string> Normalise(string name)
        {
            List<string> normalisedName = new List<string>();
            StringBuilder cach = new StringBuilder();
            int j = 0;
            int k = 0;

            for (int i = 0; i < name.Length; i++)
            {
                cach.Append(name[i]);

                switch (cach.ToString())
                {
                    case "عبد ":
                        cach.Replace(" ", "");
                        k--;
                        break;
                    case "منة الله":
                        cach.Replace("منة الله", "منةالله");
                        k--;
                        break;
                    case "احمد":
                        cach.Replace("احمد", "أحمد");
                        break;
                    case "ابراهيم":
                        cach.Replace("ابراهيم", "إبراهيم");
                        break;
                    case "على":
                        cach.Replace("على", "علي");
                        break;
                    case "Abdul-":
                        cach.Replace("-", "");
                        k--;
                        break;
                    case "Abdul ":
                        cach.Replace(" ", "");
                        k--;
                        break;
                    case "Ahmed":
                        cach.Replace("Ahmed", "Ahmad");
                        break;
                    default:
                        break;
                }
                if (cach[k] == ' ' || i == name.Length - 1)
                {
                    cach = cach.Replace(" ", "");
                    normalisedName.Add(cach.ToString());
                    j++;
                    cach.Clear();
                    k = 0;
                    continue;
                }
                k++;
            }
            return normalisedName;
        }
    }
}
