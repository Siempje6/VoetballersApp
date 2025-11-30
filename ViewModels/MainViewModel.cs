using System.Collections.ObjectModel;
using System.Threading.Tasks;


_ = LoadAsync();
}


public async Task LoadAsync()
{
    Teams.Clear();
    var teams = await _context.Teams.Include(t => t.Players).ToListAsync();
    foreach (var t in teams) Teams.Add(t);


    if (Teams.Any()) SelectedTeam = Teams.First();
}


private void LoadPlayersForSelectedTeam()
{
    Players.Clear();
    if (SelectedTeam == null) return;
    foreach (var p in SelectedTeam.Players) Players.Add(p);
}


private void AddTeam()
{
    var team = new Team { Name = "Nieuw Team" };
    _context.Teams.Add(team);
    Teams.Add(team);
    SelectedTeam = team;
}


private void DeleteTeam()
{
    if (SelectedTeam == null) return;
    if (MessageBox.Show($"Verwijder team {SelectedTeam.Name}?", "Bevestig", MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;
    _context.Teams.Remove(SelectedTeam);
    Teams.Remove(SelectedTeam);
    SelectedTeam = Teams.FirstOrDefault();
}


private void AddPlayer()
{
    if (SelectedTeam == null) return;
    var player = new Player { FirstName = "Voornaam", LastName = "Achternaam", Team = SelectedTeam };
    _context.Players.Add(player);
    SelectedTeam.Players.Add(player);
    Players.Add(player);
    SelectedPlayer = player;
}


private void DeletePlayer()
{
    if (SelectedPlayer == null) return;
    if (MessageBox.Show($"Verwijder speler {SelectedPlayer.FirstName} {SelectedPlayer.LastName}?", "Bevestig", MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;
    _context.Players.Remove(SelectedPlayer);
    SelectedTeam.Players.Remove(SelectedPlayer);
    Players.Remove(SelectedPlayer);
    SelectedPlayer = Players.FirstOrDefault();
}


public async Task SaveChangesAsync()
{
    await _context.SaveChangesAsync();
    await LoadAsync();
}
}
}