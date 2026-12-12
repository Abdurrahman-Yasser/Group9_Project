namespace Group9_Project
{
    // Jana's Work - Revised - Refined
    public class NameService
    {
        private List<string> _uniqueNames;
        private string? _uniqueName;

        public NameService()
        {
            List<string> uniqueNames = new List<string>();
            _uniqueNames = uniqueNames;
        }

        public void Add_Name(string name)
        {
            if (!string.IsNullOrWhiteSpace(name))
            {
                name = name.Trim();
                name = Utilities.Normalise(name)[0];

                if (!_uniqueNames.Contains(name))
                {
                    _uniqueName = name;
                    _uniqueNames.Add(name);
                    Console.WriteLine("Name " + name + " Has been Added.");
                }
                else { Console.WriteLine("This Name has ordered before."); }
            }
            else { Console.WriteLine("Try again"); }
        }
        public void Search_Name(string name)
        {
            if (_uniqueNames.Count() != 0)
            {
                if (!string.IsNullOrWhiteSpace(name))
                {
                    _uniqueName = Utilities.Normalise(name.Trim())[0];
                    bool check = false;

                    for (int j = 0; j < _uniqueNames.Count; j++)
                    {
                        if (_uniqueNames[j] == _uniqueName)
                        {
                            Console.WriteLine("Name " + name + " exists");
                            check = true;
                            break;
                        }

                    }
                    if (check == false)
                    {
                        Console.WriteLine("Name doesn't exist.");
                    }
                }
                else
                {
                    Console.WriteLine("Try again");
                }
            }
            else
            {
                Console.WriteLine("No names yet.");
            }
        }
        public void Display_Names()
        {
            if (_uniqueNames.Count() != 0)
            {
                foreach (var item in _uniqueNames)
                {
                    Console.WriteLine("." + item);
                }
            }
            else
            {
                Console.WriteLine("No names yet.");
            }
        }
        public void Delete_Name(string name)
        {
            if (_uniqueNames.Count() != 0)
            {
                if (!string.IsNullOrWhiteSpace(name))
                {
                    _uniqueName = Utilities.Normalise(name.Trim())[0];
                    bool removed = _uniqueNames.Remove(_uniqueName);
                    if (removed == true)
                    {
                        Console.WriteLine("Name " + name + " Has been deleted.");
                    }
                    else
                    {
                        Console.WriteLine("Name doesn't exist.");
                    }
                }
                else
                {
                    Console.WriteLine("Try again");
                }
            }
            else
            {

                Console.WriteLine("No names yet.");
            }
        }
    }
}