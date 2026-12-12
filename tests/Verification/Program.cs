using PoiRecord = Tester.TestingModel;
using ServiceRecord = NeupauerPeterAUS.Tester.TestingModel;
using CadastrePoint = NeupauerPeterAus2.Tester.TestingModel;

internal class Program
{
    private static int assertions;
    private static void Check(bool success, string message)
    {
        assertions++;
        if (!success) throw new InvalidOperationException(message);
    }

    private static void Main()
    {
        string directory = Path.Combine(Path.GetTempPath(), "aus2-verification-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        try
        {
            VerifyKd();
            VerifyStorage(directory);
            VerifyExtendibleStorage(directory);
            VerifyPreviousHeapFormat(directory);
            VerifyApps(directory);
            Console.WriteLine($"PASS: {assertions} assertions; isolated temporary data.");
        }
        finally
        {
            Directory.Delete(directory, true);
        }
    }

    private static void VerifyKd()
    {
        KdTree.KdTree<CadastrePoint> tree = new(2);
        Random random = new(7);
        List<CadastrePoint> points = Enumerable.Range(0, 100).Select(i => new CadastrePoint(i.ToString(), random.Next(12), random.Next(12))).ToList();
        foreach (CadastrePoint point in points) tree.Insert(point);
        Check(tree.GetCount() == points.Count, "KD count");
        foreach (CadastrePoint point in points)
            Check(tree.Find(point).Count == points.Count(p => p.B == point.B && p.C == point.C), "KD duplicate lookup");
        foreach (CadastrePoint point in points.Take(30)) Check(tree.Delete(point), "KD removal");
        Check(tree.GetCount() == 70, "KD remaining count");
        foreach (int shape in Enumerable.Range(0, 5))
        {
            tree = new(2);
            random = new(71 + shape);
            points = Enumerable.Range(0, 80).Select(i => new CadastrePoint(i.ToString(),
                shape == 0 ? i : shape == 1 ? 80 - i : shape == 2 ? 5 : random.Next(12),
                shape == 3 ? 5 : random.Next(12))).ToList();
            foreach (CadastrePoint point in points) tree.Insert(point);
            Check(!tree.Delete(new CadastrePoint("missing", points[0].B, points[0].C)), "Missing identity at existing coordinates");
            List<CadastrePoint> removalOrder = points.OrderBy(_ => random.Next()).ToList();
            foreach (CadastrePoint point in removalOrder)
            {
                Check(tree.Delete(new CadastrePoint(point)), "Delete by value, including duplicate identity");
                points.Remove(point);
                Check(tree.GetCount() == points.Count, "KD count after deletion");
                Check(tree.GetAllItems().Select(p => p.A).Order().SequenceEqual(points.Select(p => p.A).Order()), "KD identities after deletion");
                foreach (CadastrePoint remaining in points)
                {
                    Check(tree.Find(remaining).Select(p => p.A).Order().SequenceEqual(
                        points.Where(p => p.B == remaining.B && p.C == remaining.C).Select(p => p.A).Order()), "KD lookup after deletion");
                }
                CadastrePoint lower = new("lower", random.Next(8), random.Next(8));
                CadastrePoint upper = new("upper", lower.B + random.Next(8), lower.C + random.Next(8));
                Check(tree.IntervalFind(lower, upper).Select(p => p.A).Order().SequenceEqual(
                    points.Where(p => p.InInterval(lower, upper)).Select(p => p.A).Order()), "KD interval after deletion");
            }
            Check(tree.Root == null && !tree.Delete(removalOrder[0]), "Empty KD after all deletions");
        }
    }

    private static void VerifyStorage(string directory)
    {
        string heapPath = Path.Combine(directory, "heap.bin");
        string hashPath = Path.Combine(directory, "dynamic.bin");
        PoiRecord basic = new("A", "B", 0, "BA000AA");
        HeapFile.HeapFile<PoiRecord> heap = new(heapPath, heapPath + ".cor", 214, basic);
        DynamicHash.DynamicHash<PoiRecord> hash = new(hashPath, hashPath + ".cor", 224, basic);
        Dictionary<int, int> addresses = new();
        List<PoiRecord> records = Enumerable.Range(1, 100).Select(i => new PoiRecord("Name", "Surname", i, "BA" + i)).ToList();
        try
        {
            foreach (PoiRecord record in records) { addresses[record.Id] = heap.Insert(record); hash.Insert(record); }
            foreach (PoiRecord record in records)
            {
                PoiRecord query = record.Instance();
                Check(heap.Find(addresses[record.Id], ref query) && query.Equals(record), "Heap lookup");
                query = record.Instance();
                Check(hash.Find(ref query) && query.Equals(record), "Dynamic hash lookup");
            }
            foreach (PoiRecord record in records.Where(r => r.Id % 3 == 0))
            {
                heap.Remove(addresses[record.Id], record);
                Check(hash.Delete(record), "Dynamic hash removal");
            }
            heap.Save(); hash.SaveCor();
        }
        finally { heap.Close(); hash.Close(); }
        heap = new(heapPath, heapPath + ".cor", 214, basic);
        hash = new(hashPath, hashPath + ".cor", 224, basic);
        try
        {
            foreach (PoiRecord record in records)
            {
                PoiRecord query = record.Instance();
                bool expected = record.Id % 3 != 0;
                Check(heap.Find(addresses[record.Id], ref query) == expected, "Heap reopen");
                query = record.Instance();
                Check(hash.Find(ref query) == expected, "Dynamic hash reopen");
            }
        }
        finally { heap.Close(); hash.Close(); }
    }

    private static void VerifyExtendibleStorage(string directory)
    {
        string heapPath = Path.Combine(directory, "service-heap.bin");
        string hashPath = Path.Combine(directory, "extendible.bin");
        ServiceRecord basic = new("A", "B", 0, "BA000AA");
        HeapFile.HeapFile<ServiceRecord> heap = new(heapPath, heapPath + ".cor", 448, basic);
        NeupauerPeterAUS.Hash.ExtentibleHash<ServiceRecord> hash = new(hashPath, hashPath + ".cor", 224, basic);
        List<ServiceRecord> records = Enumerable.Range(1, 32).Select(i => new ServiceRecord("Name", "Surname", i, "BA" + i)).ToList();
        List<int> addresses = new();
        try
        {
            foreach (ServiceRecord record in records) { addresses.Add(heap.Insert(record)); hash.Insert(record); }
            heap.Save(); hash.SaveCor();
            for (int i = 0; i < records.Count; i++)
            {
                ServiceRecord query = records[i].Instance();
                Check(heap.Find(addresses[i], ref query), $"Shared heap usable after save: id={records[i].Id}, address={addresses[i]}, blocks={string.Join(";", heap.GetString())}");
                query = records[i].Instance();
                Check(hash.Find(ref query), "Extendible hash usable after save");
            }
        }
        finally { heap.Close(); hash.Close(); }
        heap = new(heapPath, heapPath + ".cor", 448, basic);
        hash = new(hashPath, hashPath + ".cor", 224, basic);
        try
        {
            hash.LoadCor();
            for (int i = 0; i < records.Count; i++)
            {
                ServiceRecord query = records[i].Instance();
                Check(heap.Find(addresses[i], ref query), "Shared heap reopen");
                query = records[i].Instance();
                Check(hash.Find(ref query), "Extendible hash reopen");
            }
        }
        finally { heap.Close(); hash.Close(); }
        hashPath = Path.Combine(directory, "empty.bin");
        hash = new(hashPath, hashPath + ".cor", 224, basic);
        try { hash.SaveCor(); } finally { hash.Close(); }
    }

    private static void VerifyPreviousHeapFormat(string directory)
    {
        string path = Path.Combine(directory, "previous-heap.dat");
        File.Copy(Path.Combine(AppContext.BaseDirectory, "fixtures", "service-heap.dat"), path);
        File.Copy(Path.Combine(AppContext.BaseDirectory, "fixtures", "service-heap.meta"), path + ".meta");
        ServiceRecord basic = new("A", "B", 0, "BA0");
        HeapFile.HeapFile<ServiceRecord> heap = new(path, path + ".meta", 448, basic);
        try
        {
            for (int id = 1; id <= 3; id++)
            {
                ServiceRecord query = new("Name", "Surname", id, "BA" + id);
                Check(heap.Find(0, ref query), "Read previous heap format");
            }
            ServiceRecord fourth = new("Name", "Surname", 4, "BA4");
            Check(heap.Insert(fourth) == 0, "Reuse previous partially filled block");
            heap.Save();
        }
        finally { heap.Close(); }
        heap = new(path, path + ".meta", 448, basic);
        try
        {
            ServiceRecord fourth = new("Name", "Surname", 4, "BA4");
            Check(heap.Find(0, ref fourth), "Reopen migrated heap data");
        }
        finally { heap.Close(); }
    }

    private static void VerifyApps(string directory)
    {
        string servicePath = Path.Combine(directory, "service");
        NeupauerPeterAUS.Managers.MainManager service = new(servicePath);
        try
        {
            Check(service.Add("Peter", "Test", "BA123AA"), "Service add");
            Check(service.FindByECV("BA123AA") != null, "Service find");
            NeupauerPeterAUS.UIModels.CustomerUI customerUI = new(service.FindByECV("BA123AA"));
            customerUI.Name = "Pavol";
            Check(service.Update(new(customerUI), false, "BA123AA"), "Service update customer without visits");
            service.Save();
            Check(service.Add("Jan", "Test", "BA456BB"), "Service add after save");
            service.Save();
        }
        finally { service.Close(); }
        service = new(servicePath);
        try
        {
            Check(service.FindByECV("BA123AA") != null && service.FindByECV("BA456BB") != null, "Service automatic reopen");
            Check(service.RemoveByEcv("BA123AA"), "Service deletion through shared heap");
            Check(service.FindByECV("BA123AA") == null && service.FindByECV("BA456BB") != null, "Service indexes after deletion");
            service.Save();
        }
        finally { service.Close(); }

        string persistentPath = Path.Combine(directory, "persistent");
        Sem2_Neupauer.Managers.MainManager persistent = new(persistentPath);
        int id = persistent.Insert("Test", "Description", new(48.1, 17.1)).Id;
        Check(persistent.FindByID(id) != null, "Persistent POI insert and find");
        persistent.Save();
        persistent = new(persistentPath);
        Check(persistent.FindByID(id) != null && persistent.Count == 1, "Persistent POI reopen");
        Check(persistent.Delete(id), "Persistent POI delete");
        persistent.Save();

        foreach (Sem1_Neupauer.Models.TreeType treeType in Enum.GetValues<Sem1_Neupauer.Models.TreeType>())
        {
            Sem1_Neupauer.Managers.MainManager spatial = new();
            spatial.InitializeTree(treeType);
            spatial.Insert("Test", "Description", "Address", new(48.1, 17.1));
            Check(spatial.GetAllItems().Count == 1, $"Spatial POI {treeType}");
        }
        NeupauerPeterAus2.Managers.MainManager cadastre = new();
        cadastre.Insert("N 48,1; E 17,1", "N 48,2; E 17,2", 1, "Test", true);
        Check(cadastre.GetAllItems().Count == 1, "Cadastre insert");
        string csv = Path.Combine(directory, "cadastre.csv");
        cadastre.Save(csv);
        cadastre = new(); cadastre.Load(csv);
        Check(cadastre.GetAllItems().Count == 1, "Cadastre CSV roundtrip");
        cadastre.Insert("N 49,1; E 18,1", "N 49,2; E 18,2", 2, "Second", true);
        Check(cadastre.FindByGPS("N 49,1; E 18,1", true).Count == 1, "Cadastre insert after CSV load");
        cadastre.Update("N 49,3; E 18,3", "N 49,4; E 18,4", 2, "Changed", true, 0);
        Check(cadastre.FindByGPS("N 49,1; E 18,1", true).Count == 0, "Cadastre old coordinates removed");
        Check(cadastre.FindItemToRemove("N 49,3; E 18,3", true).Count == 1, "Cadastre new coordinates indexed");
        Check(cadastre.Detele(0), "Cadastre deletion across shared indexes");
        Check(cadastre.GetAllItems().Count == 1, "Cadastre count after deletion");
        cadastre.Insert("N 48,1; E 17,1", "N 48,2; E 17,2", 3, "Duplicate", true);
        List<NeupauerPeterAus2.Models.KdGPSNode> candidates = cadastre.FindItemToRemove("N 48,1; E 17,1", true);
        Check(candidates.Count == 2, "Cadastre duplicate coordinates after import");
        Check(cadastre.Detele(candidates.FindIndex(node => node.BaseContainer!.Number == 3)), "Cadastre delete selected duplicate identity");
        Check(cadastre.GetAllItems().Single().BaseContainer!.Number == 1, "Cadastre retained original duplicate identity");
    }
}

