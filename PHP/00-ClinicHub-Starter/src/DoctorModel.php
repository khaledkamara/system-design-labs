<?php

declare(strict_types=1);

namespace ClinicHub\Starter;

// A simple settings screen, declared with Attritect (attritect.io), the Declared Page engine from Book Chapter 3.
// The class is the whole screen. There is no chainId here: the engine stamps and filters it.

use Attritect\Attributes\CrudPage;
use Attritect\Attributes\Field;
use Attritect\Attributes\Grid;
use Attritect\Attributes\Lookup;
use Attritect\Attributes\Required;
use Attritect\Attributes\SafeText;
use Attritect\Attributes\Search;

#[CrudPage('doctors', title: 'Doctors', itemTitle: 'Doctor', defaultSort: 'fullName', lookupText: 'fullName', permission: 'doctors')]
class DoctorModel
{
    public int $id = 0;

    #[Grid(title: 'Name', sortable: true), Field(label: 'Name'), Search('contains'), Required, SafeText(100)]
    public string $fullName = '';

    #[Grid(sortable: true), Field, Search('eq'), Required, SafeText(60)]
    public string $specialty = '';

    #[Grid(title: 'Clinic'), Field(label: 'Clinic'), Required, Lookup(ClinicModel::class)]
    public int $clinicId = 0;
}
