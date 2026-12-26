#!/bin/sh
# Says whether ErikwnkWFUI or ErikwnkCore changed since a project was last checked (the table at the end of docs/WHATS-NEW.md).
# Meant for the start of a session in one of the projects; it says nothing when there is nothing new. The only thing it writes: days
# that every project is past move from WHATS-NEW.md to WHATS-NEW-ARCHIVE.md.
#   sh tools/check-library-news.sh [folder of the project; the current one when left out]
library=$(cd "$(dirname "$0")/.." && pwd)
core="$library/../ErikwnkCore"
folder=${1:-$(pwd)}
news_file="$library/docs/WHATS-NEW.md"
archive="$library/docs/WHATS-NEW-ARCHIVE.md"

# Keeps the list short: a day that every project in the table has checked on a later day goes to the archive.
tidy() {
    oldest=$(grep '^| *[A-Za-z]* *| *`[0-9a-f]\{7,\}`' "$news_file" | cut -d'|' -f4 | tr -d ' \r' | sort | head -1)
    [ -z "$oldest" ] && return
    old_days=$(awk -v oldest="$oldest" '/^### [0-9]/ && $2 < oldest' "$news_file")
    [ -z "$old_days" ] && return

    moved=$(mktemp) && kept=$(mktemp) && all=$(mktemp) || return
    awk -v oldest="$oldest" -v moved="$moved" '
        /^## /  { away = 0 }
        /^### / { away = ($2 ~ /^[0-9]/ && $2 < oldest) }
        { if (away) print > moved; else print }
    ' "$news_file" > "$kept"

    printf '# What is new: the older entries\n\nEvery project has checked these. The current list: [WHATS-NEW.md](WHATS-NEW.md).\n\n' > "$all"
    cat "$moved" >> "$all"
    [ -f "$archive" ] && awk '/^### / { old = 1 } old' "$archive" >> "$all"
    cat "$all" > "$archive"
    cat "$kept" > "$news_file"
    rm -f "$moved" "$kept" "$all"
}
tidy

# The project is the folder of the path that has a row of its own (also a worktree below it).
row=""
for part in $(printf '%s' "$folder" | tr '\\/' '  '); do
    found=$(grep -m1 "^| *$part *| *\`[0-9a-f]\{7,\}\`" "$news_file")
    if [ -n "$found" ]; then row=$found; name=$part; break; fi
done
[ -z "$row" ] && exit 0

commit=$(printf '%s' "$row" | cut -d'|' -f3 | tr -d ' `')
date=$(printf '%s' "$row" | cut -d'|' -f4 | tr -d ' ')

# Only changes of the source count: a commit of notes alone is nothing to adapt to.
news=""
count=$(git -C "$library" log --format=%h "$commit..HEAD" -- ErikwnkWFUI | grep -c .)
[ "$count" -gt 0 ] && news="ErikwnkWFUI: $count commit(s) after $commit"

from=$(printf '%s' "$row" | sed -n 's/.*ErikwnkCore `\([0-9a-f]\{7,\}\)`.*/\1/p')
if [ -n "$from" ]; then
    count=$(git -C "$core" log --format=%h "$from..HEAD" -- '*.cs' '*.csproj' | grep -c .)
else
    from=$date
    count=$(git -C "$core" log --format=%h "--since=$date 23:59:59" -- '*.cs' '*.csproj' | grep -c .)
fi
[ "$count" -gt 0 ] && news="${news:+$news; }ErikwnkCore: $count commit(s) after $from"

[ -z "$news" ] && exit 0

echo "The libraries have changed since $name was last checked ($date): $news."
echo "Before other work, adapt the project to them: read $news_file and the git log of both libraries ($library and $core), find what this project can use, and build it in - above all, own code that a library now brings itself can go. Then build and test, and tell the user briefly what changed. Ask first only where the look or behavior of the program would change in a way the user has to decide. Commit only when the user says so."
echo "Afterwards put the library commit, the ErikwnkCore commit (in the note) and the date into the table of that file. Write back into $library/docs/MIGRATION-FEEDBACK.md under the heading of the project, also for ErikwnkCore: what was taken over (and which own code went), and what is missing, does not fit or is wished for. Change nothing else in the libraries."
