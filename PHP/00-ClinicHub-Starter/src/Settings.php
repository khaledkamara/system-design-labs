<?php

declare(strict_types=1);

namespace ClinicHub\Starter;

use Attritect\CrudEngine;
use Attritect\CrudEngineOptions;
use Attritect\Predicate;
use Attritect\Store\PdoStore;

final class Settings
{
    public static function engine(string $path): CrudEngine
    {
        $store = PdoStore::sqlite($path);
        $engine = (new CrudEngine($store, new CrudEngineOptions(multiTenancy: true, tenantProperty: 'chainId')))
            ->addPages(ClinicModel::class, DoctorModel::class, InsuranceCompanyModel::class)
            ->verify();
        if ($store->count('InsuranceCompany', Predicate::true()) === 0) {
            $seed = [
                'Clinic' => [['chainId' => 1, 'name' => 'Nile Care Smouha', 'city' => 'Alexandria'],
                             ['chainId' => 1, 'name' => 'Nile Care Dokki', 'city' => 'Giza'],
                             ['chainId' => 2, 'name' => 'Rahma Heliopolis', 'city' => 'Cairo']],
                'Doctor' => [['chainId' => 1, 'fullName' => 'Dr. Hany Fawzy', 'specialty' => 'Physiotherapy', 'clinicId' => 1],
                             ['chainId' => 1, 'fullName' => 'Dr. Salma Adel', 'specialty' => 'Dermatology', 'clinicId' => 2],
                             ['chainId' => 2, 'fullName' => 'Dr. Omar Nabil', 'specialty' => 'Pediatrics', 'clinicId' => 3]],
                'InsuranceCompany' => [['chainId' => 1, 'name' => 'Misr Health', 'requiresApproval' => true],
                                       ['chainId' => 1, 'name' => 'Delta Care', 'requiresApproval' => false],
                                       ['chainId' => 2, 'name' => 'Cairo Medical', 'requiresApproval' => true]],
            ];
            foreach ($seed as $table => $rows) {
                foreach ($rows as $row) {
                    $store->insert($table, 'id', $row);
                }
            }
        }
        return $engine;
    }
}
