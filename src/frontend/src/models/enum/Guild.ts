enum Guild {
    Nobody,
    First,
    Second,
    Third,
    Fourth,
    Fifth,
    Nth,
    Alumni,
}

export const shortGuildName = (guild: Guild) => {
    switch (guild) {
        case Guild.First:
            return "First";
        case Guild.Second:
            return "Second";
        case Guild.Third:
            return "Third";
        case Guild.Fourth:
            return "Fourth";
        case Guild.Fifth:
            return "Fifth";
        case Guild.Nth:
            return "Nth";
        case Guild.Alumni:
            return "Alumni";
        default:
            return "Nobody";
    }
};

export default Guild;
