namespace DS9.Domain;

public sealed record Reservation(Guid Id,string Room,DateOnly Arrival,DateOnly Departure,decimal Total);
public sealed class Reservations {
 private readonly object gate=new();
 private readonly Dictionary<Guid,Reservation> bookings=new();
 public Reservation Book(string room,DateOnly arrival,DateOnly departure,decimal nightlyRate){
  ArgumentException.ThrowIfNullOrWhiteSpace(room);
  if(departure<=arrival||nightlyRate<0||decimal.Round(nightlyRate,2)!=nightlyRate)throw new ArgumentException("Invalid stay or rate");
  room=room.Trim().ToUpperInvariant();
  lock(gate){
   if(bookings.Values.Any(b=>b.Room==room&&arrival<b.Departure&&b.Arrival<departure))throw new InvalidOperationException("Room unavailable");
   var r=new Reservation(Guid.NewGuid(),room,arrival,departure,checked((departure.DayNumber-arrival.DayNumber)*nightlyRate));
   bookings.Add(r.Id,r);return r;
  }
 }
 public bool Cancel(Guid id){lock(gate)return bookings.Remove(id);}
 public IReadOnlyList<Reservation> Snapshot(){lock(gate)return bookings.Values.OrderBy(b=>b.Arrival).ToArray();}
}
