// Shared combat labels. Add new values to the END of each list (Unity saves enums as numbers).

// Who an attack belongs to, so attacks don't hurt their own side
public enum Team { Player, Enemy, Neutral }

// What kind of damage it is, so things can resist it
public enum DamageType { Normal, Poison, Fire }
