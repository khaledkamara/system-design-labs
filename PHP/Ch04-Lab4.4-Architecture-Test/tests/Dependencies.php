<?php

declare(strict_types=1);

namespace ClinicHub\Modules\Tests;

/**
 * Finds which classes each class uses, from its file's namespace, class name and `use` statements (one class per
 * file, as PSR-4 has it). A small stand-in for Deptrac or PHPArkitect.
 */
final class Dependencies
{
    /** @return list<array{string, string}> pairs such as [Billing\Internal\ClaimCalculator, Scheduling\Internal\VisitLengthRules] */
    public static function all(): array
    {
        $pairs = [];
        $files = new \RecursiveIteratorIterator(new \RecursiveDirectoryIterator(__DIR__ . '/../src', \FilesystemIterator::SKIP_DOTS));
        $paths = [];
        foreach ($files as $file) {
            if ($file->getExtension() === 'php') {
                $paths[] = $file->getPathname();
            }
        }
        sort($paths);
        foreach ($paths as $path) {
            $code = (string) file_get_contents($path);
            preg_match('/^namespace\s+([^;]+);/m', $code, $ns);
            preg_match('/^(?:final\s+|abstract\s+)?(?:class|interface|enum)\s+(\w+)/m', $code, $class);
            preg_match_all('/^use\s+([^;]+);/m', $code, $uses);
            foreach ($uses[1] as $used) {
                $pairs[] = [$ns[1] . '\\' . $class[1], trim($used)];
            }
        }
        return $pairs;
    }

    public static function short(string $name): string
    {
        return str_replace('ClinicHub\Modules\\', '', $name);
    }
}
