enum Guild {
    Nobody,
    Fux,
    Trainee,
    Junior,
    Mid,
    Senior,
    Overtime,
    Retirement,
}

export const shortGuildName = (guild: Guild) => {
    switch (guild) {
        case Guild.Fux:
            return Guild[guild];
        case Guild.Trainee:
            return Guild[guild];
        case Guild.Junior:
            return Guild[guild];
        case Guild.Mid:
            return Guild[guild];
        case Guild.Senior:
            return Guild[guild];
        case Guild.Overtime:
            return Guild[guild];
        case Guild.Retirement:
            return Guild[guild];
        default:
            return Guild[Guild.Nobody];
    }
};

export default Guild;
