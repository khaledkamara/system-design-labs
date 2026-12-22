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
use Attritect\Attributes\Unique;

#[CrudPage('clinics', title: 'Clinics', itemTitle: 'Clinic', defaultSort: 'name', lookupText: 'name', permission: 'clinics')]
class ClinicModel
{
    public int $id = 0;

    #[Grid(sortable: true), Field, Search('contains'), Required, SafeText(100), Unique]
    public string $name = '';

    #[Grid(sortable: true), Field, Search('eq'), Required, SafeText(60)]
    public string $city = '';
}
