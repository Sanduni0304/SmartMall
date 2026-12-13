
from collections import deque

from config import (
    VOTE_WINDOW,
    REQUIRED_MATCHES
)


class MatchTracker:

    def __init__(self):

        self.recent_votes = deque(
            maxlen=VOTE_WINDOW
        )

    def add_vote(self, matched):

        self.recent_votes.append(bool(matched))

        match_count = sum(self.recent_votes)

        vehicle_found = (
            match_count >= REQUIRED_MATCHES
        )

        return {
            "vehicle_found": vehicle_found,
            "match_count": match_count,
            "vote_window": VOTE_WINDOW,
            "required_matches": REQUIRED_MATCHES
        }

    def reset(self):

        self.recent_votes.clear()

    def get_status(self):

        return {
            "match_count": sum(self.recent_votes),
            "vote_window": VOTE_WINDOW,
            "vehicle_found": (
                sum(self.recent_votes) >= REQUIRED_MATCHES
            )
        }
