<?php

declare(strict_types=1);

namespace ClinicHub\CapacityRace;

/** Starts several clicks at the same moment, each in its own PHP process, and collects their answers. */
final class Race
{
    /** @return list<string> each process's output ("yes", "no", or a message) */
    public static function run(string $db, string $strategy, int $clicks, int $pauseMs = 500, int $sessionId = 1): array
    {
        $script = __DIR__ . '/../bin/take-place.php';
        $procs = [];
        for ($i = 0; $i < $clicks; $i++) {
            $procs[] = proc_open([PHP_BINARY, $script, $db, $strategy, (string) $pauseMs, (string) $sessionId],
                [1 => ['pipe', 'w'], 2 => ['pipe', 'w']], $pipes[$i]);
        }
        $results = [];
        foreach ($procs as $i => $proc) {
            $results[] = trim((string) stream_get_contents($pipes[$i][1]));
            proc_close($proc);
        }
        return $results;
    }
}
