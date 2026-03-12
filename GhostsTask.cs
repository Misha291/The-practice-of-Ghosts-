using System;
using System.Text;

namespace hashes;

public class GhostsTask : 
	IFactory<Document>, IFactory<Vector>, IFactory<Segment>, IFactory<Cat>, IFactory<Robot>, 
	IMagic
{
	static Vector vector = new Vector(1, 2);
	Segment segment = new Segment(vector, new Vector(3, 4));
	Cat cat = new Cat("tot", "lazy", new DateTime(2000, 12, 20));
	Robot robot = new Robot("1", 100);
	static byte[] content = new byte[] { 1, 2, 3 };
	Document document = new Document("1", Encoding.UTF8, content);
    public Document Create()
    {
        return document;
    }

    public void DoMagic()
	{
		vector.Add(vector);
		cat.Rename("dol");
		Robot.BatteryCapacity +=200;
		content[0]++;
	}

	// Чтобы класс одновременно реализовывал интерфейсы IFactory<A> и IFactory<B> 
	// придется воспользоваться так называемой явной реализацией интерфейса.
	// Чтобы отличать методы создания A и B у каждого метода Create нужно явно указать, к какому интерфейсу он относится.
	// На самом деле такое вы уже видели, когда реализовывали IEnumerable<T>.

	Vector IFactory<Vector>.Create()
	{
		return vector;
	}

	Segment IFactory<Segment>.Create()
	{
		return segment;
	}

    Cat IFactory<Cat>.Create()
    {
		return cat;
    }

    Robot IFactory<Robot>.Create()
    {
        return robot;
    }

    // И так даллее по аналогии...
}