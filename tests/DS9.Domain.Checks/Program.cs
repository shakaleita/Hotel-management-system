using DS9.Domain;
int passed=0;
void Check(bool ok){if(!ok)throw new Exception("Assertion failed");passed++;}
void Reject(Action a){try{a();}catch(ArgumentException){passed++;return;}catch(InvalidOperationException){passed++;return;}throw new Exception("Expected rejection");}
var hotel=new Reservations();var day=new DateOnly(2027,1,1);var a=hotel.Book("R01",day,day.AddDays(2),89.95m);Check(a.Total==179.90m);
Reject(()=>hotel.Book("r01",day.AddDays(1),day.AddDays(3),90m));hotel.Book("R01",day.AddDays(2),day.AddDays(3),90m);
Reject(()=>hotel.Book("R02",day,day,50m));Reject(()=>hotel.Book("R02",day,day.AddDays(1),-1m));Check(hotel.Snapshot().Count==2);Check(hotel.Cancel(a.Id));Check(!hotel.Cancel(a.Id));hotel.Book("R01",day,day.AddDays(2),100m);Check(hotel.Snapshot().Count==2);
Console.WriteLine($"PASS: {passed} domain assertions");
